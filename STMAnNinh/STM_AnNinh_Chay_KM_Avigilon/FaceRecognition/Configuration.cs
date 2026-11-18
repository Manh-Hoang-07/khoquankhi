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
        Repositories repo;
        /// <summary>CÃ¡c repository (nhÃ¢n viÃªn, xe, Ä‘iá»ƒm giÃ¡m sÃ¡t, nháº­t kÃ½, ngÆ°á»i dÃ¹ng/vai trÃ²) dÃ¹ng chung káº¿t ná»‘i chÃ­nh.</summary>
        public Repositories Repo { get { return repo ?? (repo = new Repositories(databaseConnection)); } }
        // ip server computer
        public static string IPMayChu = "192.168.1.1";
        public string thisComputerIP = "127.0.0.1";
        // data folder
        public static string imageFolder = "DuLieuAnh";
        public static bool nhanDangKM = true;
        public static bool nhanDangNhieuKM = true;

        // database config
        public static int databaseType = 0; // không còn dùng (giữ để đọc file database.config cũ); CSDL luôn là PostgreSQL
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
        public CameraList cameras = new CameraList();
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
                frm.Message = "Lỗi kết nối tới CSDL PostgreSQL";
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

        // Các hàm có tham số @x (Dapper/Npgsql): dùng cho mọi giá trị do người dùng nhập, tránh lỗi dấu ' và SQL injection
        /// <summary>Ghi nhật ký thao tác của người dùng hiện tại vào tbl_logs (dùng tham số, an toàn với dấu ').</summary>
        public bool GhiLog(string mota)
        {
            User u = MainForm.configs.currentUser;
            return Repo.Logs.Write(thisComputerIP, GetDateTimeFromServer(), u != null ? u.Login : "", u != null ? u.Name : "", mota);
        }

        public DataTable GetTable(string commandString, object param)
        {
            return databaseConnection.GetTable(commandString, param);
        }

        public Object GetValue(string commandString, object param)
        {
            return databaseConnection.GetValue(commandString, param);
        }

        public bool ExecuteCommand(string commandString, object param)
        {
            return databaseConnection.ExecuteCommand(commandString, param);
        }

        // INSERT có tham số, lấy id vừa chèn bằng RETURNING id
        public bool ExecuteCommand(string commandString, object param, ref Int64 idTable)
        {
            commandString = commandString.TrimEnd(' ', ';');
            object ob = databaseConnection.GetValue(commandString + " RETURNING id", param);
            if (ob == null)
                return false;
            idTable = Int64.Parse(ob.ToString());
            return true;
        }

        // lệnh có tham số thường kèm 1 tham số nhị phân (ảnh)
        public bool ExecuteCommand(string commandString, object param, string blobParam, byte[] blob)
        {
            return databaseConnection.ExecuteCommand(commandString, param, blobParam, blob);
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
            // Broken = lần truy vấn gần nhất lỗi do mất kết nối tới PostgreSQL (tự về Open khi truy vấn thành công)
            return databaseConnection != null && databaseConnection.State != ConnectionState.Broken;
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

                // Xóa dữ liệu các bảng tạm của những ngày trước (không còn phụ thuộc file taobangsql_*.txt cũ)
                string[] bangTam = { "tbl_temp_crowd_events", "tbl_temp_restricted_area_events", "tbl_temp_fire_smoke_events",
                                     "tbl_temp_fight_events", "tbl_temp_fall_events", "tbl_temp_weapon_events" };
                foreach (string bang in bangTam)
                {
                    databaseConnection.ExecuteCommand("delete from " + bang + " where event_time < @t", new { t = now_0gio });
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

                // thư mục gốc chưa có thì tự tạo (CreateDirectory tạo cả các cấp cha); nếu không, hàm trả "" và
                // tên file ảnh bị ghép thành "\xxx.jpg" tức là ghi thẳng vào gốc ổ đĩa -> UnauthorizedAccessException
                if (!string.IsNullOrEmpty(imageFolder_save) && (Directory.Exists(imageFolder_save) || CreateDirectory(imageFolder_save)))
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
        // Cấu hình camera / thiết bị IO lưu trong PostgreSQL (tbl_cameras, tbl_io_devices) theo từng máy (idMayTinh).
        // idMayTinh lưu cục bộ: configFile\machine.config. File lane.config cũ chỉ còn dùng để import một lần.
        public bool isCoKM = false;
        public bool isCoBS = false;
        public bool isCoDD = false;

        private string configDirectory
        {
            get { return Path.GetDirectoryName(laneConfigFile); }
        }

        public void LoadCameraConfigFile()
        {
            try
            {
                idMayTinh = CameraRepository.LoadMachineId(configDirectory, laneConfigFile);
                // ghi ra machine.config ngay (lần đầu lấy từ lane.config cũ, file này sẽ bị đổi tên sau khi import)
                CameraRepository.SaveMachineId(configDirectory, idMayTinh);

                CameraRepository.EnsureTables(databaseConnection);

                // lần đầu chuyển sang DB: import từ lane.config cũ
                bool? daCoDuLieu = CameraRepository.HasCameras(databaseConnection, idMayTinh);
                if (daCoDuLieu == false && File.Exists(laneConfigFile))
                    ImportLaneConfigVaoDB();

                if (!CameraRepository.LoadCameras(databaseConnection, idMayTinh, cameras))
                    logger.Error("Không đọc được cấu hình camera từ DB: " + databaseConnection.LastError);
                if (!CameraRepository.LoadIODevices(databaseConnection, idMayTinh, ioDevices))
                    logger.Error("Không đọc được cấu hình thiết bị IO từ DB: " + databaseConnection.LastError);

                // Description chỉ dùng cho URL snapshot (chứa "http"). Dữ liệu import từ lane.config cũ có thể còn sót
                // chuỗi mô tả nguồn video (vd "D:\...\TEST.mp4 - [ VideoFile ]") -> xóa rỗng và ghi lại DB cho gọn
                bool daDonDescription = false;
                for (int i = 0; i < cameras.Count; i++)
                {
                    string moTa = cameras[i].Description;
                    if (!string.IsNullOrEmpty(moTa) && !moTa.Contains("http"))
                    {
                        cameras[i].Description = "";
                        daDonDescription = true;
                    }
                }
                if (daDonDescription)
                {
                    logger.Information("Đã xóa Description không phải URL của camera và ghi lại DB");
                    SaveCameraConfigFile();
                }

                // ghi log nguồn của từng camera để dễ kiểm tra khi camera không chạy (không ghi mật khẩu)
                for (int i = 0; i < cameras.Count; i++)
                    logger.Information("Camera " + (i + 1) + ": enable=" + cameras[i].Enable + ", type=" + cameras[i].CameraType + ", source=" + cameras[i].VideoSource);
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        private void ImportLaneConfigVaoDB()
        {
            try
            {
                CameraList camsCu = new CameraList();
                IODeviceSource[] ioCu = new IODeviceSource[ioDevices.Length];
                for (int i = 0; i < ioCu.Length; i++)
                    ioCu[i] = new IODeviceSource();

                CameraRepository.ImportFromLaneConfig(laneConfigFile, camsCu, ioCu);

                if (!CameraRepository.SaveAll(databaseConnection, idMayTinh, camsCu, ioCu))
                {
                    logger.Error("Import lane.config vào DB thất bại: " + databaseConnection.LastError);
                    return;
                }

                // giữ file cũ làm bản sao lưu, không đọc lại nữa
                string backup = laneConfigFile + ".migrated";
                if (File.Exists(backup))
                    backup = laneConfigFile + "." + DateTime.Now.ToString("yyyyMMddHHmmss") + ".migrated";
                File.Move(laneConfigFile, backup);
                logger.Information("Đã import cấu hình camera từ lane.config vào DB (" + camsCu.Count + " camera). File cũ: " + backup);
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public void SaveCameraConfigFile()
        {
            try
            {
                CameraRepository.SaveMachineId(configDirectory, idMayTinh);

                if (!CameraRepository.SaveAll(databaseConnection, idMayTinh, cameras, ioDevices))
                {
                    logger.Error("Không lưu được cấu hình camera vào DB: " + databaseConnection.LastError);
                    MessageBox.Show("Không lưu được cấu hình camera vào CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                MessageBox.Show(ex.ToString());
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

                var prm = new Dictionary<string, object>();
                if (!ExecuteCommand("update tbl_options set " +
                    "page_record_count = " + P(prm, soBanGhiPhanTrang) + ", " +
                    "page_face_count = " + P(prm, soKhuonMatPhanTrang) + " , " +
                    "departments_json = " + P(prm, luuDSPhongBan) + ", " +
                    "positions_json = " + P(prm, luuDSChucVu) + ", " +
                    "groups_json = " + P(prm, luuDSNhom) + ", " +
                    "locations_json = " + P(prm, luuDSDiaDiem) + ", " +
                    "min_face_detect_width = " + P(prm, minChieuRongKMPhatHien) + ", " +
                    "max_face_detect_width = " + P(prm, maxChieuRongKMPhatHien) + ", " +
                    "group_merge_seconds = " + P(prm, tgGomNhom) + ", " +
                    "is_save_face_without_feature = " + P(prm, isLuuKMKhongCoDacTrung) + ", " +
                    "min_score_threshold = " + P(prm, nguongScoreThapNhat) + ", " +
                    "max_score_threshold = " + P(prm, nguongScoreCaoNhat) + ", " +
                    "elasticsearch_result_limit = " + P(prm, ghKetQuaTrongElasticSearch) + ", " +
                    "face_search_retention_months = " + P(prm, soThangLuuDuLieuFaceSearch) + ", " +
                    "match_trackbar_threshold = " + P(prm, nguongChonTrackbarDoiChieu) + ", " +
                    "match_trackbar_threshold2 = " + P(prm, nguongChonTrackbarDoiChieu2) + ", " +
                    "is_group_similar_match = " + P(prm, isGomNhomDoiChieuGiong) + ", " +
                    "is_group_different_match = " + P(prm, isGomNhomDoiChieuKhac) + ", " +
                    "different_match_group_score_limit = " + P(prm, diemGHGomNhomDoiChieuKhac) + ", " +
                    "is_age_gender = " + P(prm, isTuoiGioiTinh) + ", " +
                    "is_show_registered_image = " + P(prm, isHienKemAnhDangKy) + ", " +
                    "is_separate_threshold_for_clear_face = " + P(prm, isDatNguongRiengChoMatRoNet) + ", " +
                    "face_width_threshold2 = " + P(prm, doRongKMNguong2) + ", " +
                    "mqtt_server_json = " + P(prm, ttMQTTServer) + ", " +
                    "alert_countdown_seconds = " + P(prm, thoiGianHienCanhBaoPopup) + ", " +         
                    "is_emotion = " + P(prm, isFaceEmotion) + ", " +
                    "extra_recognition_face_count = " + P(prm, gioiHanSoHangDoiGuiDenAi) + ", " +
                    "lock_recognition_after_open_seconds = " + P(prm, gioiHanTongThoiGianNhanDang) + ", " +                    
                    "is_mask_glasses_beard = " + P(prm, isFaceKhauTrangKinhRau) + " where ID = 0", prm))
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

            if (ExecuteCommand("update tbl_company_infos set company_name = @name, company_address = @addr, company_tel = @tel, website = @web, logo_company_image = @LogoCompanyByte, company_name_report = @nameRep, company_address_report = @addrRep where id = 0",
                new { name = companyName1, addr = companyAddress1, tel = tel, web = website1, nameRep = companyNameReport1, addrRep = companyAddressReport1 },
                "LogoCompanyByte", logoCompanyByte))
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
                StaticPool.SaveToLogFile("CheckDatabaseConnection lỗi: " + connection.LastError); // ghi nguyên nhân thật vào log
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
        // RBAC: NhomUser (tên cũ) = Vai trò (tbl_roles). Mỗi người dùng có đúng 1 vai trò (tbl_user_roles) và
        // quyền của người dùng = quyền của vai trò (tbl_role_permissions), KHÔNG chỉnh riêng cho từng người dùng.
        // Các trường quyền kiểu cũ trong User/NhomUser (QuanLyNhanVien = "Xem=True;Them=True;..." ...)
        // vẫn được giữ để các form không phải đổi; chúng được tính từ mã quyền ở tbl_permissions.

        // Đăng ký 1 giá trị làm tham số @pN trong từ điển prm và trả về tên tham số để ghép vào câu SQL.
        // Dùng thay cho việc nối trực tiếp dữ liệu người dùng vào chuỗi SQL (an toàn với dấu ' và SQL injection).
        public static string P(Dictionary<string, object> prm, object value)
        {
            string name = "p" + prm.Count;
            prm[name] = value ?? "";
            return "@" + name;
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


        // Ô "Xem" là điều kiện của Thêm/Sửa/Xóa: tick Thêm/Sửa/Xóa thì tự tick Xem; bỏ tick Xem thì bỏ các ô còn lại cùng hàng.
        public static void LinkViewCheckbox(CheckBox xem, params CheckBox[] others)
        {
            foreach (CheckBox o in others)
            {
                CheckBox c = o;
                c.CheckedChanged += (s, e) => { if (c.Checked && !xem.Checked) xem.Checked = true; };
            }
            xem.CheckedChanged += (s, e) => { if (!xem.Checked) foreach (CheckBox o in others) o.Checked = false; };
        }


        #endregion

        #region nhom user

        public int nextNhomUserID = 0;
        public void LoadNhomUsers()
        {
            nhomUsers.Clear();
            try
            {
                foreach (STM.Data.RoleRecord r in Repo.Rbac.GetRoles())
                {
                    NhomUser nhomUser = new NhomUser();
                    nhomUser.ID = r.Id;
                    nhomUser.TenNhom = r.Name;
                    nhomUser.GhiChu = r.Description ?? "";
                    ApplyPermissions(nhomUser, r.Permissions);

                    nhomUsers.Add(nhomUser);
                    nextNhomUserID = nhomUser.ID + 1;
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
                int i = 1;
                dataGridView.Rows.Add(i.ToString(), StaticPool.language != "en-US" ? "TẤT CẢ" : "ALL", "");
                foreach (STM.Data.RoleRecord r in Repo.Rbac.GetRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    dataGridView.Rows.Add(i.ToString(), r.Name, r.Description ?? "");

                    if (r.Name == currentTenNhom)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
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
                foreach (STM.Data.RoleRecord r in Repo.Rbac.GetRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                    cbxTenNhom.Items.Add(r.Name);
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
                int newId = Repo.Rbac.AddRole(nhomUser.TenNhom, nhomUser.GhiChu, PermissionCodes(nhomUser));
                if (newId > 0)
                {
                    nhomUser.ID = newId;
                    nhomUsers.Add(nhomUser);
                    nextNhomUserID = nhomUser.ID + 1;

                    string mota = "Thêm vai trò mới " + nhomUser.TenNhom;
                    MainForm.configs.GhiLog(mota);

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
            if (Repo.Rbac.UpdateRole(nhomUser.ID, nhomUserNew.TenNhom, nhomUserNew.GhiChu, PermissionCodes(nhomUser)))
            {
                nhomUser = nhomUserNew;
                string mota = "Sửa vai trò " + nhomUser.TenNhom;
                MainForm.configs.GhiLog(mota);

                return true;
            }

            return false;
        }

        public bool DeleteNhomUser(NhomUser nhomUser)
        {
            if (nhomUser == nhomUsers.GetNhomUserByID(currentUser.IdNhomUser))
            {
                MessageBox.Show("Không thể xóa Vai trò đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("Bạn có thực sự muốn xóa Vai trò này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (Repo.Rbac.DeleteRole(nhomUser.ID))
                    {
                        nhomUsers.Remove(nhomUser);
                        string mota = "Xóa vai trò " + nhomUser.TenNhom;
                        MainForm.configs.GhiLog(mota);

                        return true;
                    }

                }
            }
            return false;
        }

        // xóa toàn bộ người dùng thuộc 1 vai trò (dùng khi xóa vai trò)
        public bool DeleteUsersOfGroup(int idNhomUser)
        {
            return Repo.Rbac.DeleteUsersOfRole(idNhomUser);
        }

        // chuyển toàn bộ người dùng của vai trò cũ sang vai trò mới (dùng khi xóa vai trò)
        public bool MoveUsersToGroup(int idNhomUserCu, int idNhomUserMoi)
        {
            return Repo.Rbac.MoveUsers(idNhomUserCu, idNhomUserMoi);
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
                foreach (STM.Data.UserRecord r in Repo.Rbac.GetUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = CryptorEngine.Decrypt(r.Login, true);
                    user.Password = CryptorEngine.Decrypt(r.PasswordHash, true);
                    user.IdNhomUser = r.RoleId;
                    user.Description = r.Description ?? "";
                    ApplyPermissions(user, r.Permissions);

                    users.Add(user);
                    nextUserID = user.ID + 1;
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
                int i = 0;
                foreach (STM.Data.UserRecord r in Repo.Rbac.GetUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    NhomUser nhom = nhomUsers.GetNhomUserByID(r.RoleId);
                    string login = CryptorEngine.Decrypt(r.Login, true);
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhom != null ? nhom.TenNhom : "", r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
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
                int i = 0;
                foreach (STM.Data.UserRecord r in Repo.Rbac.GetUsersOfRole(idNhomUser))
                {
                    i++;
                    string login = CryptorEngine.Decrypt(r.Login, true);
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhomUsers.GetNhomUserByID(idNhomUser).TenNhom, r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        // gắn vai trò cho người dùng (1 người dùng = 1 vai trò; quyền lấy theo vai trò, không lưu riêng)
        // đồng bộ quyền đang giữ trong bộ nhớ theo vai trò của người dùng
        void SyncUserPermissions(User user)
        {
            NhomUser nhom = nhomUsers.GetNhomUserByID(user.IdNhomUser);
            if (nhom != null) ApplyPermissions(user, PermissionCodes(nhom));
        }

        STM.Data.UserRecord ToUserRecord(User u)
        {
            return new STM.Data.UserRecord
            {
                Id = u.ID,
                Name = u.Name,
                Login = CryptorEngine.Encrypt(u.Login, true),
                PasswordHash = CryptorEngine.Encrypt(u.Password, true),
                Description = u.Description,
                WebLogin = NodeJSWebEncrypt(u.Login),
                WebPasswordHash = NodeJSWebEncrypt(u.Password)
            };
        }

        // Add User
        public bool AddUser(User user)
        {
            int newId = Repo.Rbac.AddUser(ToUserRecord(user), user.IdNhomUser);
            if (newId > 0)
            {
                user.ID = newId;
                SyncUserPermissions(user);
                users.Add(user);
                nextUserID = user.ID + 1;

                string mota = "Thêm tài khoản mới " + user.Name;
                MainForm.configs.GhiLog(mota);

                return true;
            }

            return false;
        }

        // Edit User
        public bool EditUser(User user, User userNew)
        {
            STM.Data.UserRecord rec = ToUserRecord(userNew);
            rec.Id = user.ID;
            if (Repo.Rbac.UpdateUser(rec, userNew.IdNhomUser))
            {
                // quyền: lấy theo vai trò mới (giữ ngữ nghĩa cũ), nhóm: lấy từ userNew
                user.IdNhomUser = userNew.IdNhomUser;
                SyncUserPermissions(user);
                user = userNew;
                string mota = "Sửa tài khoản " + user.Name;
                MainForm.configs.GhiLog(mota);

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
                    if (Repo.Rbac.DeleteUser(user.ID))
                    {
                        users.Remove(user);
                        string mota = "Xóa tài khoản mới " + user.Name;
                        MainForm.configs.GhiLog(mota);

                        return true;
                    }

                }
            }
            return false;
        }

        // ChangePassword
        public bool ChangePassword(string newPassword)
        {
            if (Repo.Rbac.ChangePassword(currentUser.ID, CryptorEngine.Encrypt(newPassword, true)))
            {
                currentUser.Password = newPassword;
                string mota = "Đổi mật khẩu " + currentUser.Name;
                MainForm.configs.GhiLog(mota);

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

                foreach (string name in Repo.Rbac.GetUserNames())
                    cbxUser.Items.Add(name);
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

                Int64 idTable = Repo.Employees.Insert(RepoMap.ToRecord(nhanVien));
                if (idTable > 0)
                {
                    nhanVien.ID = (Int32)idTable;
                    nhanViens.Add(nhanVien);      

                    string mota = "Thêm mới thông tin nhân viên, họ tên " + nhanVien.HoTen + ", điện thoại: " + nhanVien.DienThoai + ", phòng ban: " + nhanVien.PhongBan;
                    MainForm.configs.GhiLog(mota);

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
                if (Repo.Employees.SetGroup(nhanVien_Moi.ID, nhanVien_Moi.Nhom))
                {
                    //Log
                    string mota = "Sửa thông tin nhóm, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.GhiLog(mota);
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
                if (Repo.Employees.Update(RepoMap.ToRecord(nhanVien_Moi)))
                {
                    //Log
                    string mota = "Sửa thông tin nhân viên, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.GhiLog(mota);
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
            if (Repo.Employees.Delete(nhanVien.ID))
            {

                nhanViens.Remove(nhanVien);

                string mota = "Xoá thông tin nhân viên, họ tên " + nhanVien.HoTen;
                MainForm.configs.GhiLog(mota);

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
                MainForm.configs.GhiLog(mota);



                var pRec = RepoMap.Point(0, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Repo.Points.Insert(pRec) > 0)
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

                var pRec = RepoMap.Point(diemGiamSat.ID, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Repo.Points.Update(pRec))
                {
                    diemGiamSat = diemGiamSatNew;
                    string mota = "Sửa điểm giám sát " + diemGiamSat.TenDiemGS;
                    MainForm.configs.GhiLog(mota);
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
                MainForm.configs.GhiLog(mota);

                if (Repo.Points.Delete(diemGiamSat.ID))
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
                    MainForm.configs.GhiLog(mota);
                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    MainForm.configs.GhiLog(mota);
                }
                var vRec = RepoMap.Vehicle(0, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Repo.Vehicles.Insert(vRec) > 0)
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
                    MainForm.configs.GhiLog(mota);

                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    MainForm.configs.GhiLog(mota);

                }
                var vRec = RepoMap.Vehicle(0, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Repo.Vehicles.Insert(vRec) > 0)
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
                    MainForm.configs.GhiLog(mota);

                }
                else
                {
                    string mota = "sửa biển số đặc biệt " + plateNumber;
                    MainForm.configs.GhiLog(mota);

                }

                var vRec = RepoMap.Vehicle(currentVehicle.ID, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Repo.Vehicles.Update(vRec))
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
                    MainForm.configs.GhiLog(mota);

                }
                else
                {
                    string mota = "xóa biển số đặc biệt " + vehicle.PlateNumber;
                    MainForm.configs.GhiLog(mota);

                }


                if (Repo.Vehicles.Delete(vehicle.ID))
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
