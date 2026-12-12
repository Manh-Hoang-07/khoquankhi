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
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Models.Mqtt;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Forms.Setup.General;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region variable
        public string oemInfo = "";
        public string oemLogoFilePath = Application.StartupPath + @"\oemLogo.jpg";
        public static string ResServer = Application.StartupPath + @"\STMAnNinh_RestServer.txt";

        public static string oemInfoFilePath = Application.StartupPath + @"\oemInfo.txt";

        #region config file
        public string duongDanhThuMucChayApp = Application.StartupPath;
        public static string databaseConfigFile = Application.StartupPath + @"\configFile\database.config";    

        private string configDirectory = Application.StartupPath + @"\configFile";
        private string appSettingsFile = Application.StartupPath + @"\configFile\" + AppSettingsFile.FileName;
        #endregion

        #region database connection info
        // database connection
        public ElasticClient clientES = null;
        /// <summary>Kết nối PostgreSQL dùng chung (Pg\Db): lệnh nào lỗi thì ném exception; lỗi cuối cùng nằm ở <see cref="lastDbError"/>.</summary>
        public Db db = null;
        public string lastDbError = "";
        Repositories repo;
        /// <summary>CÃ¡c repository (nhÃ¢n viÃªn, xe, Ä‘iá»ƒm giÃ¡m sÃ¡t, nháº­t kÃ½, ngÆ°á»i dÃ¹ng/vai trÃ²) dÃ¹ng chung káº¿t ná»‘i chÃ­nh.</summary>
        public Repositories Repo { get { return repo ?? (repo = new Repositories(db)); } }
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
        public static string databasePassword = "";
        public static bool databaseEnableMARS = false;
        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        /// <summary>Cổng web chia sẻ ảnh trên máy chủ ảnh (imageServer.port trong connection.json).</summary>
        public static int imageServerPort = 85;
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

        public List<string> dsPhongBan = new List<string>();
        public List<string> dsChucVu = new List<string>();
        public List<string> dsNhom = new List<string>();
        public List<string> dsDiaDiem = new List<string>();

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

        public ThongTinObjectKhongHienThi thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();

        public DateTime thoigianStartPhanMem = DateTime.Now;
        public DateTime thoigianTamHoanXuLy = DateTime.Now;
        public bool isKichHienThongTinBS = false;
        public bool isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
        #region remember login
        public bool rememberLogin = true;
        public string login = "";
        public string password = "";   // mật khẩu ghi nhớ: dạng rõ chỉ trong bộ nhớ, trong file được mã hóa DPAPI (LocalSecret)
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
        //thanh truot 50-100 tuong ung nguong 45-90
        public double ptdt_a = 0;
        public double ptdt_b = 0;

        // ElasticSearch service
        private readonly string Elasticsearch_serviceName = "elasticsearch-service-x64";
        private readonly int Elasticsearch_serviceTimeOut = 5000;

        // các AI được bật theo cấu hình camera
        public bool isCoKM = false;
        public bool isCoBS = false;
        public bool isCoDD = false;

        // Server giám sát: quyền, vai trò, người dùng dùng chung + giám sát + chỉ có ở server (thiết lập camera)
        public static readonly string[] AppModules = { "common", "giamsat", "giamsat_server" };
        // module gán cho vai trò tạo mới trong ứng dụng này
        const string OwnModule = "giamsat";

        // nhóm người dùng / người dùng
        public int nextNhomUserID = 0;
        public int nextUserID = 0;
        // Current User
        public User currentUser = null;

        // logger
        public static ILogger logger = new LoggerConfiguration()
             .MinimumLevel.Information()
             // ghi đệm, xả xuống đĩa mỗi giây thay vì mỗi dòng log
             .WriteTo.File("logs\\" + Application.ProductName + ".txt", retainedFileCountLimit: 30, rollingInterval: RollingInterval.Day,
                 buffered: true, flushToDiskInterval: TimeSpan.FromSeconds(1))
             .CreateLogger();

        // khi thoát tiến trình, xả nốt phần log còn trong bộ đệm
        private static readonly bool daDangKyXaLog = DangKyXaLogKhiThoat();
        private static bool DangKyXaLogKhiThoat()
        {
            AppDomain.CurrentDomain.ProcessExit += (s, e) =>
            {
                var dong = logger as IDisposable;
                if (dong != null) dong.Dispose();
            };
            return true;
        }
        #endregion

        #region Constructor
        // Designer của Visual Studio cũng chạy hàm khởi tạo này (ngay trong tiến trình của Visual Studio)
        private static bool IsDesignTime
        {
            get
            {
                if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return true;
                using (Process process = Process.GetCurrentProcess())
                {
                    string name = process.ProcessName;
                    return name.Equals("devenv", StringComparison.OrdinalIgnoreCase)
                        || name.StartsWith("DesignToolsServer", StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        public Configuration()
        {
            if (IsDesignTime)
            {
                // chỉ tạo đối tượng để form dựng được: không đọc/ghi file cấu hình, không kết nối, không thoát ứng dụng
                db = new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword });
                return;
            }

            LoadAppSettingFile();

            // create database connection (cấu hình đã được DatabaseBootstrap kiểm tra trong Program.Main)
            ConnectionConfig cc = DatabaseBootstrap.Current;
            db = cc != null
                ? new Db(cc.ToPgOptions(DatabaseBootstrap.AppName(null)))
                : new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword });
            db.Error += db_Error;

            string dbError;
            if (!db.Ping(out dbError))
            {
                lastDbError = dbError;
                logger.Error("Không kết nối được CSDL PostgreSQL: " + dbError);
                frmMessage frm = new frmMessage();
                frm.Message = "Lỗi kết nối tới CSDL PostgreSQL";
                frm.ShowDialog();

                Application.Exit();
            }
            else
                NapCauHinhMay();   // trước mọi lần lưu (vd màn đăng nhập), vì file không còn giữ các giá trị này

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
    }
}
