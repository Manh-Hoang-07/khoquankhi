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
using Pg;
using Serilog;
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
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Connection;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region variable
        public string oemInfo = "";
        public string oemLogoFilePath = Application.StartupPath + @"\oemLogo.jpg";

        public static string oemInfoFilePath = Application.StartupPath + @"\oemInfo.txt";

        #region config file
        public string duongDanhThuMucChayApp = Application.StartupPath;

        private string configDirectory = Application.StartupPath + @"\configFile";
        private string appSettingsFile = Application.StartupPath + @"\configFile\" + AppSettingsFile.FileName;
        #endregion

        #region database connection info
        // database connection
        public ElasticClient clientES = null;
        /// <summary>Káº¿t ná»‘i CSDL chÃ­nh vÃ  cÃ¡c thao tÃ¡c trÃªn nÃ³.</summary>
        public AppDatabase Database;
        public Db db { get { return Database != null ? Database.Connection : null; } }
        Repositories repo;
        /// <summary>CÃƒÂ¡c repository (nhÃƒÂ¢n viÃƒÂªn, xe, Ã„â€˜iÃ¡Â»Æ’m giÃƒÂ¡m sÃƒÂ¡t, nhÃ¡ÂºÂ­t kÃƒÂ½, ngÃ†Â°Ã¡Â»Âi dÃƒÂ¹ng/vai trÃƒÂ²) dÃƒÂ¹ng chung kÃ¡ÂºÂ¿t nÃ¡Â»â€˜i chÃƒÂ­nh.</summary>
        public Repositories Repo { get { return repo ?? (repo = new Repositories(db)); } }
        // ip server computer
        public static string IPMayChu = "192.168.1.1";
        public string thisComputerIP = "127.0.0.1";
        // data folder
        public static string imageFolder = @"D:\DuLieuAnh";
        public static bool nhanDangKM = true;
        public static bool nhanDangNhieuKM = true;

        /// <summary>Duong dan vlc.exe (Tuy chon > Thiet lap chung); luu trong configFile\appsettings.json.</summary>
        public string duongDanVlc = "";

        // database config
        public static int databaseType = 0; // khÃ´ng cÃ²n dÃ¹ng (giá»¯ Ä‘á»ƒ Ä‘á»c file database.config cÅ©); CSDL luÃ´n lÃ  PostgreSQL
        public static string databaseServerName = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public static string databaseName = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public static int databaseAuthentication = 0;
        public static string databaseUserName = "";
        public static string databasePassword = "";
        public static bool databaseEnableMARS = false;
        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        /// <summary>Cá»•ng web chia sáº» áº£nh trÃªn mÃ¡y chá»§ áº£nh (imageServer.port trong connections.json).</summary>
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
        public int aiMaxRequestsPerServer = STM_AnNinh.Integration.Api.AiHttp.DefaultMaxRequestsPerServer;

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

        // mÃ¡y chá»§ SigLIP xÃ¡c nháº­n láº¡i khÃ³i chÃ¡y (AppSigLIP)
        public string apiSigLIPIP = "127.0.0.1";
        public int apiSigLIPPort = 8010;
        public string apiSigLIPKey = "";
        public int siglipTimeoutMs = 2000;

        public string apiBienSoIP = "127.0.0.1";
        public int apiBienSoPort = 88;
        public string apiBienSoKey = "";
        public string apiBienSoPath = "";

        // AI NgÆ°á»i (PAR) â€” nháº­n diá»‡n toÃ n thÃ¢n + Ä‘áº·c trÆ°ng, riÃªng vá»›i khuÃ´n máº·t vÃ  biá»ƒn sá»‘.
        // AI chá»‰ tráº£ káº¿t quáº£ JSON vá» app; app tá»± ghi Elasticsearch tblpar_yyyy_MM.
        public string apiParIP = "127.0.0.1";
        public int apiParPort = 88;
        public string apiParKey = "";
        public string apiParPath = "";

        public string ipMayTinh = "127.0.0.1";//má»¥c Ä‘Ã­ch dÃ¹ng cho 1 sá»‘ dá»± Ã¡n lÆ°u áº£nh á»Ÿ cÃ¡c mÃ¡y xá»­ lÃ½ vÃ  chia sáº» hÃ¬nh áº£nh qua http
        public bool isSuDungTimerChinhXac = false;
        public bool isTestKhongXoaAnh = false;
        public int postRestService = 5501;//cá»•ng 5500 Ä‘Ã£ cÃ³ chuong trinh khac sá»­ dá»¥ng
        public int gioiHanSoHangDoiGuiDenAi = 3;
        public int gioiHanTongThoiGianNhanDang = 5000;//miligiay

        #region giÃ¡ trá»‹ lÆ°u trong tblOption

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
        public string amThanhCanhBao = ""; // Ä‘Æ°á»ng dáº«n file .wav tá»± chá»n; rá»—ng = dÃ¹ng file máº·c Ä‘á»‹nh trong thÆ° má»¥c sound

        public double diemDoiChieuGH = 0.50;
        public double diemDoiChieuGH2 = 0.50;

        public int ghKetQuaTrongElasticSearch = 500;
        public int soThangLuuDuLieuFaceSearch = 12;//thÃ´ng sá»‘ nÃ y liÃªn quan tá»›i dung lÆ°á»£ng file database elasticsearch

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
        public string password = "";   // máº­t kháº©u ghi nhá»›: dáº¡ng rÃµ chá»‰ trong bá»™ nhá»›, trong file Ä‘Æ°á»£c mÃ£ hÃ³a DPAPI (LocalSecret)
        #endregion

        #region layout hiá»ƒn thá»‹ Ä‘Æ¡n vá»‹ %
        public double rongPanelCamera = 26.43;
        public double caoPanelDoiTuong = 20.11;
        public double rongPanelKhuonMat = 30;
        public double rongPanelBienSo = 30;
        #endregion

        #region thÃ´ng tin vá» Ä‘Æ¡n vá»‹ sá»­ dá»¥ng
        public string companyName = "CÃ”NG TY Cá»” PHáº¦N BIá»‚N Báº C";
        public string companyAddress = "15 B19 NGHÄ¨A TÃ‚N, Cáº¦U GIáº¤Y, HÃ€ Ná»˜I";
        public string companyTel = "";
        public string companyWebsite = "www.bienbacsecurity.com.vn";
        public Image logoCompanyImage = null;
        // thÃ´ng tin in trÃªn hÃ³a Ä‘Æ¡n
        public string companyNameReport = "CÃ”NG TY Cá»” PHáº¦N BIá»‚N Báº C";
        public string companyAddressReport = "15 B19 NGHÄ¨A TÃ‚N, Cáº¦U GIáº¤Y, HÃ€ Ná»˜I";
        #endregion

        #region lane setting
        public int idMayTinh = 0;
        public CameraList cameras = new CameraList();
        #endregion

        // information about ticket

        public string MaDuyNhat_DongCanhBao = "";
        public Int64 IDEvent_DongCanhBao = -1;

        public int bienDoID_GomNhom = 100;//BiÃªn Ä‘á»™ ID gom nhÃ³m

        //phuong trinh duong thang ap dung cho thanh truong phan tram chinh xac
        //thanh truot 50-100 tuong ung nguong 45-90
        public double ptdt_a = 0;
        public double ptdt_b = 0;

        // cÃ¡c AI Ä‘Æ°á»£c báº­t theo cáº¥u hÃ¬nh camera
        public bool isCoKM = false;
        public bool isCoBS = false;
        public bool isCoDD = false;


        #endregion

        #region Constructor
        // Designer cá»§a Visual Studio cÅ©ng cháº¡y hÃ m khá»Ÿi táº¡o nÃ y (ngay trong tiáº¿n trÃ¬nh cá»§a Visual Studio)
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
                // chá»‰ táº¡o Ä‘á»‘i tÆ°á»£ng Ä‘á»ƒ form dá»±ng Ä‘Æ°á»£c: khÃ´ng Ä‘á»c/ghi file cáº¥u hÃ¬nh, khÃ´ng káº¿t ná»‘i, khÃ´ng thoÃ¡t á»©ng dá»¥ng
                Database = new AppDatabase(new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword }));
                return;
            }

            LoadAppSettingFile();

            // create database connection (cáº¥u hÃ¬nh Ä‘Ã£ Ä‘Æ°á»£c DatabaseBootstrap kiá»ƒm tra trong Program.Main)
            ConnectionConfig cc = DatabaseBootstrap.Current;
            Database = new AppDatabase(cc != null
                ? new Db(cc.ToPgOptions(DatabaseBootstrap.AppName(null)))
                : new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword }));

            if (!Database.CheckConnection())
            {
                AppLog.Add(LogType.Error, LogModule.App, "KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c CSDL PostgreSQL", data: new { dbError = Database.LastError });
                frmMessage frm = new frmMessage();
                frm.Message = "Lá»—i káº¿t ná»‘i tá»›i CSDL PostgreSQL";
                frm.ShowDialog();

                Application.Exit();
            }
            else
                NapCauHinhMay();   // trÆ°á»›c má»i láº§n lÆ°u (vd mÃ n Ä‘Äƒng nháº­p), vÃ¬ file khÃ´ng cÃ²n giá»¯ cÃ¡c giÃ¡ trá»‹ nÃ y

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

    }
}
