
using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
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
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Integration.Mqtt;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Users;
using RestSharp;
using STM_KhaiThac_AnNinh.Forms.Setup.General;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Core
{
    public partial class Configuration
    {
        public string oemInfo = "";
        public bool localReport = false;
        public TuKyThuatCollection tuKyThuats = new TuKyThuatCollection();
        public MayTinhCollection mayTinhs = new MayTinhCollection();

        #region variable
        public bool isGuiLenhCapNhatThongTin = false;
        public bool isDangChayBaoCaoBieuDo = false;

        #region config file
        public static string oemInfoFilePath = Application.StartupPath + @"\oemInfo.txt";
        public static string localReportFilePath = Application.StartupPath + @"\STM_KhaiThac_AnNinh_localReport.txt";

        public string duongDanhThuMucChayApp = Application.StartupPath;
    
        // File cấu hình (JSON) trong configFile; các file cũ (database_AnNinh.config, database_Cam.config, dbelasticsearch.json,
        // setting_BaoCao.config) được tự chuyển sang 2 file này ở lần chạy đầu (LegacyConfigMigration)
        public static readonly string configFolder = Path.Combine(Application.StartupPath, "configFile");
        /// <summary>Kết nối: CSDL chính, máy ghi hình VMS, Elasticsearch, máy chủ ảnh (Models/Settings/AppConnections.cs).</summary>
        public static readonly string connectionsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "STM", "STM_AnNinh_KhaiThac", "connections.json");
        /// <summary>Thiết lập của máy này (Models/Settings/AppSettings.cs).</summary>
        public static readonly string appSettingsFile = Path.Combine(configFolder, "appsettings.json");

        public static string ipMayXuLyKhuonMat = "127.0.0.1";
        public static int imageServerPort = 85;
        public static int vmsApiPort = 10243;
        public static int vmsRecordPort = 10248;
        public static string ipMayXuLyBienSo = "127.0.0.1";
        public static string ipMayLuuElasticBienSo = "127.0.0.1";
        #endregion

        public Int64 id_FaceInfo_DK_BaoCao = -1;
        public byte[] dacDiemKM_tuFileAnh = null;
        public string dacDiemKM_tuFileAnh_string = "";
        public string faceID_tuFileAnh = "";
        public Image faceImage_tuFileAnh = null;

        public ElasticClient clientES = null;
        #region database connection info
        // database connection
        /// <summary>Kết nối PostgreSQL dùng chung (Pg.Db): lệnh nào lỗi thì ném exception; lỗi cuối cùng nằm ở lastDbError.</summary>
        public Db db = null;
        public string lastDbError = "";
        Repositories repo;
        public Repositories Repo { get { return repo ?? (repo = new Repositories(db, GetVmsDb)); } }

        // CSDL ghi hình ViewPro/VMS (mục vms.database trong connections.json): chỉ để tra file video khi bấm "Xem video". Chưa cấu hình thì null.
        Db dbVms;
        bool vmsDaNap;
        /// <summary>Quên kết nối VMS đang giữ: lần "Xem video" sau dùng cấu hình mới.</summary>
        public void ResetVmsDatabase()
        {
            vmsDaNap = false;
            dbVms = null;
            repo = null;   // repository ghi hình nhớ tên bảng của CSDL cũ
        }

        public Db GetVmsDb()
        {
            if (!vmsDaNap)
            {
                vmsDaNap = true;
                try
                {
                    PgOptions vms = LoadVmsDatabase();
                    if (vms != null) dbVms = new Db(vms);
                }
                catch (Exception ex)
                {
                    logger.Error("Không tạo được kết nối CSDL VMS: " + ex.ToString());
                }
            }
            return dbVms;
        }
        // ip server computer
        public static string IPMayChu = "127.0.0.1";
        public string ipMayChuLuuAnh = "127.0.0.1";
        public string thisComputerIP = "127.0.0.1";
        // data folder
        public static string imageFolder = "DuLieuAnh";
        public static bool nhanDangKM = true;
        public static bool nhanDangNhieuKM = true;

        // database config
        public static int databaseType = 0; // 0: sql server, 1: ms access
        public static string databaseServerName = "localhost"; // PostgreSQL: host hoặc host:port
        public static string databaseName = "dbstmanninh";
        public static int databaseAuthentication = 0;
        public static string databaseUserName = "";
        public static string databasePassword = "";
        public static bool databaseEnableMARS = false;

        public static int databaseType_Cam = 0; // 0: sql server, 1: ms access
        public static string databaseServerName_Cam = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public static string databaseName_Cam = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public static int databaseAuthentication_Cam = 0;
        public static string databaseUserName_Cam = "";
        public static string databasePassword_Cam = "";
        public static bool databaseEnableMARS_Cam = false;

        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        #endregion

        // Thoi gian dong bo voi may chu
        /// <summary>
        /// Giờ hiện tại dùng cho giao diện và dữ liệu ghi xuống (vd. ngày tạo lịch mở cửa). Trước đây là biến tự cộng 1 giây
        /// theo timer nên lệch dần; thực chất vẫn là giờ máy này (GetDateTimeFromServer trả DateTime.Now), nay lấy thẳng.
        /// </summary>
        public DateTime ServerTimeNow { get { return DateTime.Now; } }

        // option check auto start with windows
        public bool autoStartWithWindows = false;
        public bool isLockMaxMinProgram = true;
        public bool isKhoiDongLaiPMLuc0Gio = true;

        public int timerNDKM = 0;
        public JsonLuaChonCamera jsonLuaChonCamera = new JsonLuaChonCamera();
        public JsonLuaChonIODevice jsonLuaChonIODevice = new JsonLuaChonIODevice();

        public bool isIO = false;
        public bool isSMS = false;
        public bool isEmail = false;

        public int CheDoXoaDuLieu = 0;//0 la khong xoa, 1 la xoa theo thoi gian, 2 la xoa tran dung luong
        public int soNgayTuDongXoaDuLieu = 10;
        public int dungLuongXoaTran = 5; //gb gioi han dung luong bat dau xoa      
        public bool isNhanDangNhieuKM = false;
        public int thoiGianGiuMoCua = 1;

        public string apiFaceIP = "127.0.0.1";
        public int apiFacePort = 88;
        public string apiFaceKey = "";

        public string vlcLink = "C:\\Program Files (x86)\\VideoLAN\\VLC\\vlc.exe";
        public bool isMayNoiBoCATP = false;

        // Tài khoản VMS để lấy token xem lại video (POST /vms/get_token, cổng 10243). Mật khẩu lưu mã hóa DPAPI trong file cấu hình.
        public static string vmsUser = "admin";
        public static string vmsPassword = "";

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

        public bool isHienMauDoiTuongCanhBao = true;
        public int thoiGianHienCanhBaoPopup = 7;//giay
        #endregion

        public List<JsonLichMoCua> listLichThu2 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu3 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu4 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu5 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu6 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu7 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichCN = new List<JsonLichMoCua>();

        public MqttClient_Subscriber mqtt_Subscriber = new MqttClient_Subscriber();
        public MqttClient_Subscriber mqtt_Subscriber_Device = new MqttClient_Subscriber();

        #region remember login
        public bool rememberLogin = true;
        public string login = "";
        public string password = "";   // mật khẩu ghi nhớ: dạng rõ chỉ trong bộ nhớ, trong file được mã hóa DPAPI (LocalSecret)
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

        // information about ticket
        public UserCollection users = new UserCollection();
        public RoleCollection roles = new RoleCollection();
        public NhanVienCollection nhanViens = new NhanVienCollection();
        public VehicleCollection vehicles = new VehicleCollection();
        public DiemGSCollection diemGSs = new DiemGSCollection();

        public LichMoCuaCollection lichMoCuas = new LichMoCuaCollection();

        public ThongTinObjectKhongHienThi thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
        public int bienDoID_GomNhom = 100;//Biên độ ID gom nhóm
        // logger
        /// <summary>
        /// Mức log, đổi được lúc chạy: đọc từ configFile\appsettings.json (khóa "logLevel")
        /// (Verbose, Debug, Information, Warning, Error, Fatal). Không khai báo thì dùng Information.
        /// Phải khai báo trước logger (khởi tạo static theo thứ tự trong file).
        /// </summary>
        public static readonly Serilog.Core.LoggingLevelSwitch logLevelSwitch = new Serilog.Core.LoggingLevelSwitch(Serilog.Events.LogEventLevel.Information);

        public static ILogger logger = CreateLogger();

        // Đường dẫn tuyệt đối theo thư mục exe: đường dẫn tương đối "logs\log.txt" bị tính theo thư mục làm việc hiện tại,
        // nên khi tự khởi động cùng Windows log rơi vào System32, còn Designer của Visual Studio thì tạo thư mục logs trong mã nguồn.
        static ILogger CreateLogger()
        {
            if (IsDesignerProcess()) return Serilog.Core.Logger.None;
            try
            {
                return new LoggerConfiguration()
                     .MinimumLevel.ControlledBy(logLevelSwitch)
                     .WriteTo.File(Path.Combine(Application.StartupPath, "logs", "log.txt"), retainedFileCountLimit: 30, rollingInterval: RollingInterval.Day)
                     .CreateLogger();
            }
            catch (Exception ex)
            {
                // không tạo được thư mục/file log (thiếu quyền ghi): chạy tiếp không ghi log, thay vì lỗi khởi tạo cả lớp Configuration
                StaticPool.SaveToLogFile_AppUnhandle("Không tạo được log Serilog: " + ex.Message);
                return Serilog.Core.Logger.None;
            }
        }

        // Designer của Visual Studio (.NET Framework) chạy form ngay trong devenv.exe: không ghi log khi đó
        static bool IsDesignerProcess()
        {
            try { return string.Equals(Process.GetCurrentProcess().ProcessName, "devenv", StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        /// <summary>Đặt mức log theo tên (không phân biệt hoa thường). Tên không hợp lệ thì giữ mức hiện tại.</summary>
        /// <summary>Đang chạy trên luồng giao diện (STA) hay không: thông báo MessageBox chỉ hiện ở luồng giao diện, luồng nền thì chỉ ghi log.</summary>
        public static bool IsUiThread()
        {
            return System.Threading.Thread.CurrentThread.GetApartmentState() == System.Threading.ApartmentState.STA;
        }

        public static void SetLogLevel(string level)
        {
            Serilog.Events.LogEventLevel lv;
            if (!string.IsNullOrWhiteSpace(level) && Enum.TryParse(level.Trim(), true, out lv) && Enum.IsDefined(typeof(Serilog.Events.LogEventLevel), lv))
                logLevelSwitch.MinimumLevel = lv;
            else if (!string.IsNullOrWhiteSpace(level))
                logger.Warning("Mức log không hợp lệ trong appsettings.json: '" + level + "', giữ " + logLevelSwitch.MinimumLevel);
        }
        #endregion

        #region Constructor
        public Configuration()
        {
            LoadAppSettingFile();

            // create database connection
            // PostgreSQL: databaseServerName có thể là "host" hoặc "host:port"
            db = new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword });
            db.Error += db_Error;

            string dbError;
            if (!db.Ping(out dbError))
            {
                lastDbError = dbError;
                logger.Error("Không kết nối được CSDL PostgreSQL: " + dbError);
                frmMessage frm = new frmMessage();
                frm.Message = Lang.T("Lỗi kết nối tới CSDL PostgreSQL");
                frm.ShowDialog();

                Application.Exit();
            }

            LoadOEMinfo();
            CheckLocalReport();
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

        /// <summary>Lỗi của lần Try gần nhất (null nếu thành công), để giao diện báo lý do cho người dùng.</summary>
        public Exception lastTryError;

        // Exception vừa được db_Error ghi log (theo luồng), để Try không ghi trùng
        [ThreadStatic] static Exception lastLoggedException;

        public T Try<T>(Func<T> action, T onError)
        {
            lastTryError = null;
            try { return action(); }
            catch (Exception ex)
            {
                lastTryError = ex;
                lastDbError = ex.Message;
                // lỗi đi qua lớp Db đã được ghi log ở db_Error; lỗi khác (NullReference, định dạng...) ghi ở đây để không bị nuốt im lặng
                if (!ReferenceEquals(ex, lastLoggedException))
                {
                    try { logger.Error("Lỗi trong thao tác dữ liệu: " + ex); } catch { }
                }
                return onError;
            }
        }

        /// <summary>Mô tả ngắn lỗi của lần Try gần nhất, bằng tiếng Việt cho người dùng.</summary>
        public string DescribeLastError()
        {
            Exception ex = lastTryError;
            var pg = ex as Npgsql.PostgresException;
            if (pg != null && pg.SqlState == "23505") return Lang.T("dữ liệu bị trùng (ví dụ tên đăng nhập đã tồn tại).");
            if (pg != null && pg.SqlState == "23503") return Lang.T("dữ liệu đang được sử dụng ở nơi khác.");
            return ex != null ? ex.Message : Lang.T("lỗi không xác định (xem nhật ký).");
        }

        void ShowTryError(string action)
        {
            MessageBox.Show(action + ": " + DescribeLastError(), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            lastLoggedException = ex;
            logger.Error("SQL lỗi: " + ex.Message + " | " + sql);
        }

        // Lưu ý: tên cũ, thực chất trả giờ máy này (không hỏi máy chủ). Giữ tên vì còn nhiều chỗ gọi.
        public DateTime GetDateTimeFromServer()
        {
            return DateTime.Now;
        }

        #endregion

        #region Bộ IO, tủ kỹ thuật, máy tính giám sát (trạng thái thiết bị: dữ liệu cấu hình từ PostgreSQL, trạng thái nhận qua MQTT)
        /// <summary>Danh sách bộ IO (khai báo ở STM_CanhBao_Server / STM_CanhBao_Client); tủ kỹ thuật chỉ tham chiếu.</summary>
        public List<IoModuleObject> ioModules = new List<IoModuleObject>();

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
                    list.Add(CabinetMap.ToObject(r));
                ioModules = list;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading table IoModules: " + ex.Message);
            }
        }

        // load tủ kỹ thuật (kèm điểm báo động và camera); nạp bộ IO trước để tham chiếu
        public void LoadTuKyThuat()
        {
            try
            {
                LoadIoModules();
                var loaded = new TuKyThuatCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
                foreach (CabinetDetail d in Repo.Cabinets.GetAllWithDevices())
                    loaded.Add(CabinetMap.ToObject(d));
                tuKyThuats = loaded;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading table TuKyThuat: " + ex.Message);
            }
        }

        // load máy tính giám sát
        public void LoadMayTinhGiamSat()
        {
            try
            {
                var loaded = new MayTinhCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
                foreach (MonitoredComputerRecord r in Repo.Computers.GetAll())
                    loaded.Add(CabinetMap.ToObject(r));
                mayTinhs = loaded;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading table MayTinhGiamSat: " + ex.Message);
            }
        }
        #endregion



        public List<string> listFileCanXoa = new List<string>();

        public void LoadOEMinfo()
        {
            //// check file existance

        }

        public void CheckLocalReport()
        {

            if (File.Exists(localReportFilePath))
            {
                localReport = true;
            }
        }
    }
}
