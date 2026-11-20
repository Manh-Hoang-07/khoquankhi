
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
using RestSharp;
using STM_KhaiThac_AnNinh.ObjectClass;

namespace STM_KhaiThac_AnNinh
{
    public class Configuration
    {
        public string oemInfo = "";
        public bool localReport = false;
        public TuKyThuatCollection tuKyThuats = new TuKyThuatCollection();
        public MayTinhCollection mayTinhs = new MayTinhCollection();

        #region variable
        public bool isGuiLenhCapNhatThongTin = false;
        public bool isDangChayBaoCaoCapNhat = false;
        public bool isDangChayBaoCaoCapNhatBanDoSo = false;
        public bool isDangChayBaoCaoBieuDo = false;

        #region config file
        public static string oemInfoFilePath = Application.StartupPath + @"\oemInfo.txt";
        public static string localReportFilePath = Application.StartupPath + @"\STM_KhaiThac_AnNinh_localReport.txt";

        public string duongDanhThuMucChayApp = Application.StartupPath;
    
        public static string databaseConfigFile = Application.StartupPath + @"\configFile\database_AnNinh.config";
        public static string databaseConfigFile_Cam = Application.StartupPath + @"\configFile\database_Cam.config";

        public static string dbelasticsearch = Application.StartupPath + @"\configFile\dbelasticsearch.json";

        public static string ipMayXuLyKhuonMat = "127.0.0.1";
        public static string ipMayXuLyBienSo = "127.0.0.1";
        public static string ipMayLuuElasticBienSo = "127.0.0.1";

        private string laneConfigFile = Application.StartupPath + @"\configFile\lane_BaoCao.config";
        private string appSettingFile = Application.StartupPath + @"\configFile\setting_BaoCao.config";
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

        // CSDL ghi hình ViewPro/VMS (configFile\database_Cam.config): chỉ để tra file video khi bấm "Xem video". Không có file cấu hình thì null.
        Db dbVms;
        bool vmsDaNap;
        public Db GetVmsDb()
        {
            if (!vmsDaNap)
            {
                vmsDaNap = true;
                try
                {
                    if (File.Exists(databaseConfigFile_Cam))
                    {
                        LoadDatabaseConfigFile_Cam(databaseConfigFile_Cam);
                        if (!string.IsNullOrWhiteSpace(databaseName_Cam) && databaseName_Cam.IndexOf('\\') < 0)
                            dbVms = new Db(new PgOptions { Host = databaseServerName_Cam, Database = databaseName_Cam, Username = databaseUserName_Cam, Password = databasePassword_Cam, ApplicationName = "STM-KhaiThac-VMS" });
                    }
                }
                catch (Exception ex)
                {
                    logger.Error("Không đọc được database_Cam.config: " + ex.ToString());
                }
            }
            return dbVms;
        }
        // ip server computer
        public static string IPMayChu = "192.168.1.1";
        public string ipMayChuLuuAnh = "127.0.0.1";
        public string thisComputerIP = "127.0.0.1";
        // data folder
        public static string imageFolder = "DuLieuAnh";
        public static bool nhanDangKM = true;
        public static bool nhanDangNhieuKM = true;

        // database config
        public static int databaseType = 0; // 0: sql server, 1: ms access
        public static string databaseServerName = "localhost"; // PostgreSQL: host hoặc host:port
        public static string databaseName = "dbstmanninh_test";
        public static int databaseAuthentication = 0;
        public static string databaseUserName = "";
        public static string databasePassword = "spthai";
        public static bool databaseEnableMARS = false;

        public static int databaseType_Cam = 0; // 0: sql server, 1: ms access
        public static string databaseServerName_Cam = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public static string databaseName_Cam = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public static int databaseAuthentication_Cam = 0;
        public static string databaseUserName_Cam = "";
        public static string databasePassword_Cam = "spthai";
        public static bool databaseEnableMARS_Cam = false;

        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        #endregion

        // Thoi gian dong bo voi may chu
        public DateTime ServerTimeNow = DateTime.Now;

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
        public string login = "admin";
        public string password = "12345";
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

        public Camera[] cameras = new Camera[] { new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera() };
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
        public static ILogger logger = new LoggerConfiguration()
             .MinimumLevel.Debug()
             .WriteTo.File("logs\\log.txt", retainedFileCountLimit: 30, rollingInterval: RollingInterval.Day)
             .CreateLogger();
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
                frm.Message = "Lỗi kết nối tới CSDL PostgreSQL";
                frm.ShowDialog();

                Application.Exit();
            }
            else
            {
                // KHÔNG tự nâng cấp CSDL khi khởi động: chỉ báo nếu thiếu version
                string loiVersion = CheckSchemaVersion();
                if (loiVersion != null)
                    MessageBox.Show(loiVersion + Environment.NewLine + Environment.NewLine + "Chạy \"" + Path.GetFileName(Application.ExecutablePath) + " --migrate\" (module khaithac) hoặc nhờ quản trị viên chạy \"--migrate\" của STM_CanhBao_Server (module canhbao) trước khi dùng đủ chức năng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            User u = MainForm.configs.currentUser;
            return Try(() => Repo.Logs.Write(thisComputerIP, GetDateTimeFromServer(), u != null ? u.Login : "", u != null ? u.Name : "", mota));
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
            logger.Error("SQL lỗi: " + ex.Message + " | " + sql);
        }

        /// <summary>Version CSDL cao nhất đã áp dụng của một module trong tbl_schema_versions (0 nếu chưa có).</summary>
        public int GetSchemaVersion(string module)
        {
            bool exists = db.Scalar<bool>("select to_regclass('tbl_schema_versions') is not null");
            if (!exists) return 0;
            return db.Scalar<int?>("select max(version) from tbl_schema_versions where module = @module", new { module = module }) ?? 0;
        }

        /// <summary>Thông báo (hoặc null nếu đủ) khi CSDL chưa được nâng cấp. Phần mềm KHÔNG tự nâng cấp khi khởi động: chạy "--migrate" của phần mềm sở hữu module.</summary>
        public string CheckSchemaVersion()
        {
            try
            {
                var thieu = new List<string>();
                int khaithac = GetSchemaVersion(SchemaModuleKhaiThac);
                if (khaithac < MinSchemaKhaiThac) thieu.Add("module '" + SchemaModuleKhaiThac + "' version " + khaithac + " (cần >= " + MinSchemaKhaiThac + ", chạy \"--migrate\" của phần mềm này)");
                int canhbao = GetSchemaVersion(SchemaModuleCanhBao);
                if (canhbao < MinSchemaCanhBao) thieu.Add("module '" + SchemaModuleCanhBao + "' version " + canhbao + " (cần >= " + MinSchemaCanhBao + ", chạy \"--migrate\" của STM_CanhBao_Server)");
                return thieu.Count == 0 ? null : "CSDL chưa được nâng cấp: " + string.Join("; ", thieu) + ".";
            }
            catch (Exception ex)
            {
                logger.Error("Kiểm tra version CSDL lỗi: " + ex);
                return "Không kiểm tra được version CSDL: " + ex.Message;
            }
        }

        public const string SchemaModuleKhaiThac = "khaithac";
        public const int MinSchemaKhaiThac = 1;
        /// <summary>Module của STM_CanhBao_Server (bộ IO, điểm báo động, camera của tủ kỹ thuật).</summary>
        public const string SchemaModuleCanhBao = "canhbao";
        public const int MinSchemaCanhBao = 4;   // V004: tbl_events (gộp sự kiện cảnh báo AI)

        // get current datetime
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
                tuKyThuats.Clear();
                foreach (CabinetDetail d in Repo.Cabinets.GetAllWithDevices())
                    tuKyThuats.Add(CabinetMap.ToObject(d));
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
                mayTinhs.Clear();
                foreach (MonitoredComputerRecord r in Repo.Computers.GetAll())
                    mayTinhs.Add(CabinetMap.ToObject(r));
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading table MayTinhGiamSat: " + ex.Message);
            }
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
        public string CreateImageFolder()
        {
            try
            {
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = GetDateTimeFromServer();
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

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
        public string GetFolder(string tenFolder)
        {
            try
            {
                string imageFolder_save = imageFolder + @"\" + tenFolder;

                return imageFolder_save;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }

            return "";
        }
        public string CreateImageFolderC(string tenFolder)
        {
            try
            {
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = GetDateTimeFromServer();
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save + "\\" + tenFolder);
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
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = GetDateTimeFromServer();
                    // create source directory
                    imageFolder_save += @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");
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
        public string GetImageFolder_DKXeThang()
        {
            try
            {
                DateTime now = GetDateTimeFromServer();
                string imageFolder_save = imageFolder + @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");

                return imageFolder_save;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }

            return "";
        }
        #endregion

        #region create directory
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
        #endregion
        #endregion

        public List<string> listFileCanXoa = new List<string>();

        public void LoadOEMinfo()
        {
            //oemInfo = "";
            //// check file existance
            //if (File.Exists(oemInfoFilePath))
            //{
            //    oemInfo = File.ReadAllText(oemInfoFilePath);
            //}

            //if (oemInfo == "PMH")
            //{
            //    StaticPool.SystemName = "STM AI AN NINH BIỂN BẠC";
            //    StaticPool.SystemDescription = "M KHAI THÁC DỮ LIỆU AI AN NINH";
            //    StaticPool.copyright = "Copyright © Silver Sea Software 2010 - 2023";
            //    StaticPool.buildDate = "Buid Date: 19/04/2023";
            //}
            //else if (oemInfo == "MOBIFONE")
            //{
            //    StaticPool.SystemName = "mFACE RECOGNITION";
            //    StaticPool.SystemDescription = "PHẦN MỀM KHAI THÁC DỮ LIỆU AI AN NINH";
            //    StaticPool.copyright = "Copyright © Mobifone Global - 2023";
            //    StaticPool.buildDate = "Buid Date: 19/04/2023";
            //}
        }

        public void CheckLocalReport()
        {
            //localReport = false;
            //localReport = true;

            if (File.Exists(localReportFilePath))
            {
                localReport = true;
            }
        }
        #region Camera config
        // Load lane config file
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


                    #region camera1
                    if (xmlIn.Name != "camera1")
                        throw new ApplicationException("can't find camera1 node in config file.");

                    cameras[0].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[0].Name = xmlIn.GetAttribute("name");
                    cameras[0].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[0].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[0].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[0].Login = xmlIn.GetAttribute("login");
                    cameras[0].Password = xmlIn.GetAttribute("password");
                    cameras[0].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[0].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[0].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[0].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[0].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[0].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[0].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[0].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[0].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera2
                    if (xmlIn.Name != "camera2")
                        throw new ApplicationException("can't find camera2 node in config file.");

                    cameras[1].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[1].Name = xmlIn.GetAttribute("name");
                    cameras[1].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[1].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[1].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[1].Login = xmlIn.GetAttribute("login");
                    cameras[1].Password = xmlIn.GetAttribute("password");
                    cameras[1].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[1].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[1].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[1].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[1].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[1].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[1].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[1].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[1].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera3
                    if (xmlIn.Name != "camera3")
                        throw new ApplicationException("can't find camera3 node in config file.");

                    cameras[2].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[2].Name = xmlIn.GetAttribute("name");
                    cameras[2].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[2].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[2].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[2].Login = xmlIn.GetAttribute("login");
                    cameras[2].Password = xmlIn.GetAttribute("password");
                    cameras[2].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[2].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[2].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[2].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[2].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[2].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[2].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[2].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[2].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera4
                    if (xmlIn.Name != "camera4")
                        throw new ApplicationException("can't find camera4 node in config file.");

                    cameras[3].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[3].Name = xmlIn.GetAttribute("name");
                    cameras[3].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[3].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[3].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[3].Login = xmlIn.GetAttribute("login");
                    cameras[3].Password = xmlIn.GetAttribute("password");
                    cameras[3].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[3].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[3].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[3].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[3].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[3].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[3].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[3].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[3].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera5
                    if (xmlIn.Name != "camera5")
                        throw new ApplicationException("can't find camera5 node in config file.");

                    cameras[4].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[4].Name = xmlIn.GetAttribute("name");
                    cameras[4].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[4].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[4].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[4].Login = xmlIn.GetAttribute("login");
                    cameras[4].Password = xmlIn.GetAttribute("password");
                    cameras[4].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[4].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[4].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[4].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[4].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[4].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[4].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[4].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[4].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera6
                    if (xmlIn.Name != "camera6")
                        throw new ApplicationException("can't find camera6 node in config file.");

                    cameras[5].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[5].Name = xmlIn.GetAttribute("name");
                    cameras[5].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[5].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[5].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[5].Login = xmlIn.GetAttribute("login");
                    cameras[5].Password = xmlIn.GetAttribute("password");
                    cameras[5].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[5].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[5].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[5].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[5].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[5].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[5].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[5].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[5].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera7
                    if (xmlIn.Name != "camera7")
                        throw new ApplicationException("can't find camera7 node in config file.");

                    cameras[6].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[6].Name = xmlIn.GetAttribute("name");
                    cameras[6].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[6].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[6].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[6].Login = xmlIn.GetAttribute("login");
                    cameras[6].Password = xmlIn.GetAttribute("password");
                    cameras[6].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[6].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[6].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[6].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[6].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[6].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[6].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[6].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[6].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                    #endregion

                    #region camera8
                    if (xmlIn.Name != "camera8")
                        throw new ApplicationException("can't find camera8 node in config file.");

                    cameras[7].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                    cameras[7].Name = xmlIn.GetAttribute("name");
                    cameras[7].VideoSource = xmlIn.GetAttribute("videoSource");
                    cameras[7].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                    cameras[7].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                    cameras[7].Login = xmlIn.GetAttribute("login");
                    cameras[7].Password = xmlIn.GetAttribute("password");
                    cameras[7].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                    cameras[7].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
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

                    cameras[7].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                        cameras[7].MotionRegions = xmlIn.GetAttribute("motionRegions");
                    if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                        cameras[7].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                    cameras[7].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                    cameras[7].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                    cameras[7].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                    cameras[7].Description = xmlIn.GetAttribute("description");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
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
            //try
            //{
            //    // open file
            //    FileStream fs = new FileStream(laneConfigFile, FileMode.Create);
            //    // create XML writer
            //    XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

            //    // use indenting for readability
            //    xmlOut.Formatting = System.Xml.Formatting.Indented;

            //    // start document
            //    xmlOut.WriteStartDocument();

            //    // main node
            //    xmlOut.WriteStartElement("configuration");

            //    // CHECK LANE SETTING node
            //    xmlOut.WriteStartElement("CameraSetting");
            //    xmlOut.WriteAttributeString("idMayTinh", idMayTinh.ToString());

            //    xmlOut.WriteEndElement();

            //    #region camera1
            //    xmlOut.WriteStartElement("camera1");
            //    xmlOut.WriteAttributeString("id", cameras[0].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[0].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[0].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[0].Chanel.ToString());

            //    xmlOut.WriteAttributeString("streamIndex", cameras[0].StreamIndex.ToString());

            //    xmlOut.WriteAttributeString("login", cameras[0].Login);
            //    xmlOut.WriteAttributeString("password", cameras[0].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[0].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[0].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[0].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[0].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[0].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[0].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[0].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[0].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[0].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[0].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[0].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[0].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[0].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[0].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[0].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[0].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[0].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[0].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[0].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[0].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[0].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[0].Description);               

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera2
            //    xmlOut.WriteStartElement("camera2");
            //    xmlOut.WriteAttributeString("id", cameras[1].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[1].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[1].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[1].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[1].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[1].Login);
            //    xmlOut.WriteAttributeString("password", cameras[1].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[1].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[1].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[1].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[1].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[1].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[1].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[1].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[1].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[1].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[1].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[1].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[1].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[1].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[1].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[1].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[1].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[1].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[1].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[1].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[1].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[1].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[1].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera3
            //    xmlOut.WriteStartElement("camera3");
            //    xmlOut.WriteAttributeString("id", cameras[2].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[2].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[2].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[2].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[2].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[2].Login);
            //    xmlOut.WriteAttributeString("password", cameras[2].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[2].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[2].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[2].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[2].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[2].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[2].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[2].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[2].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[2].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[2].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[2].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[2].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[2].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[2].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[2].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[2].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[2].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[2].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[2].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[2].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[2].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[2].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera4
            //    xmlOut.WriteStartElement("camera4");
            //    xmlOut.WriteAttributeString("id", cameras[3].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[3].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[3].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[3].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[3].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[3].Login);
            //    xmlOut.WriteAttributeString("password", cameras[3].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[3].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[3].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[3].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[3].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[3].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[3].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[3].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[3].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[3].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[3].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[3].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[3].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[3].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[3].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[3].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[3].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[3].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[3].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[3].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[3].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[3].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[3].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera5
            //    xmlOut.WriteStartElement("camera5");
            //    xmlOut.WriteAttributeString("id", cameras[4].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[4].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[4].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[4].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[4].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[4].Login);
            //    xmlOut.WriteAttributeString("password", cameras[4].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[4].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[4].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[4].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[4].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[4].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[4].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[4].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[4].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[4].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[4].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[4].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[4].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[4].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[4].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[4].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[4].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[4].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[4].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[4].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[4].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[4].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[4].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera6
            //    xmlOut.WriteStartElement("camera6");
            //    xmlOut.WriteAttributeString("id", cameras[5].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[5].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[5].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[5].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[5].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[5].Login);
            //    xmlOut.WriteAttributeString("password", cameras[5].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[5].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[5].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[5].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[5].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[5].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[5].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[5].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[5].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[5].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[5].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[5].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[5].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[5].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[5].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[5].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[5].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[5].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[5].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[5].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[5].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[5].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[5].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera7
            //    xmlOut.WriteStartElement("camera7");
            //    xmlOut.WriteAttributeString("id", cameras[6].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[6].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[6].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[6].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[6].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[6].Login);
            //    xmlOut.WriteAttributeString("password", cameras[6].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[6].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[6].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[6].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[6].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[6].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[6].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[6].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[6].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[6].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[6].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[6].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[6].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[6].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[6].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[6].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[6].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[6].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[6].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[6].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[6].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[6].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[6].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region camera8
            //    xmlOut.WriteStartElement("camera8");
            //    xmlOut.WriteAttributeString("id", cameras[7].ID.ToString());
            //    xmlOut.WriteAttributeString("name", cameras[7].Name);
            //    xmlOut.WriteAttributeString("videoSource", cameras[7].VideoSource);
            //    xmlOut.WriteAttributeString("chanel", cameras[7].Chanel.ToString());
            //    xmlOut.WriteAttributeString("streamIndex", cameras[7].StreamIndex.ToString());
            //    xmlOut.WriteAttributeString("login", cameras[7].Login);
            //    xmlOut.WriteAttributeString("password", cameras[7].Password);
            //    xmlOut.WriteAttributeString("cameraType", cameras[7].CameraType.ToString());
            //    xmlOut.WriteAttributeString("streamType", cameras[7].StreamType.ToString());
            //    xmlOut.WriteAttributeString("protocolType", cameras[7].ProtocolType.ToString());
            //    xmlOut.WriteAttributeString("resolution", cameras[7].Resolution);
            //    xmlOut.WriteAttributeString("quality", cameras[7].Quality);
            //    xmlOut.WriteAttributeString("frameRate", cameras[7].FrameRate.ToString());

            //    xmlOut.WriteAttributeString("enableDualStream", cameras[7].EnableDualStream.ToString());
            //    xmlOut.WriteAttributeString("streamType2", cameras[7].StreamType2.ToString());

            //    xmlOut.WriteAttributeString("flipX", cameras[7].FlipX.ToString());
            //    xmlOut.WriteAttributeString("flipY", cameras[7].FlipY.ToString());
            //    xmlOut.WriteAttributeString("rotare90", cameras[7].Rotare90.ToString());
            //    xmlOut.WriteAttributeString("textOverlay", cameras[7].TextOverlay.ToString());
            //    xmlOut.WriteAttributeString("textOverlayColor", cameras[7].TextOverlayColor.Name);
            //    xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[7].TextOverlayLocation).ToString());
            //    xmlOut.WriteAttributeString("textOverlaySize", cameras[7].TextOverlaySize.ToString());

            //    xmlOut.WriteAttributeString("displayRate", cameras[7].DisplayRate.ToString());

            //    xmlOut.WriteAttributeString("motionRegions", cameras[7].MotionRegions.ToString());
            //    xmlOut.WriteAttributeString("displayMotionRegion", cameras[7].DisplayMotionRegion.ToString());

            //    xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[7].UsingDeinterlaceFilter.ToString());
            //    xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[7].DeinterlaceFilterName.ToString());
            //    xmlOut.WriteAttributeString("usingPlugins", cameras[7].UsingPlugins.ToString());
            //    xmlOut.WriteAttributeString("description", cameras[7].Description);

            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device1
            //    xmlOut.WriteStartElement("IODevice1");
            //    xmlOut.WriteAttributeString("enable", ioDevices[0].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[0].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[0].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[0].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[0].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[0].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[0].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[0].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[0].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[0].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[0].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device2
            //    xmlOut.WriteStartElement("IODevice2");
            //    xmlOut.WriteAttributeString("enable", ioDevices[1].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[1].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[1].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[1].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[1].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[1].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[1].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[1].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[1].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[1].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[1].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device3
            //    xmlOut.WriteStartElement("IODevice3");
            //    xmlOut.WriteAttributeString("enable", ioDevices[2].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[2].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[2].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[2].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[2].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[2].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[2].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[2].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[2].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[2].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[2].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device4
            //    xmlOut.WriteStartElement("IODevice4");
            //    xmlOut.WriteAttributeString("enable", ioDevices[3].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[3].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[3].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[3].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[3].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[3].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[3].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[3].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[3].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[3].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[3].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device5
            //    xmlOut.WriteStartElement("IODevice5");
            //    xmlOut.WriteAttributeString("enable", ioDevices[4].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[4].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[4].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[4].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[4].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[4].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[4].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[4].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[4].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[4].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[4].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device6
            //    xmlOut.WriteStartElement("IODevice6");
            //    xmlOut.WriteAttributeString("enable", ioDevices[5].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[5].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[5].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[5].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[5].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[5].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[5].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[5].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[5].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[5].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[5].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device7
            //    xmlOut.WriteStartElement("IODevice7");
            //    xmlOut.WriteAttributeString("enable", ioDevices[6].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[6].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[6].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[6].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[6].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[6].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[6].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[6].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[6].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[6].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[6].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    #region io device8
            //    xmlOut.WriteStartElement("IODevice8");
            //    xmlOut.WriteAttributeString("enable", ioDevices[7].Enable.ToString());
            //    xmlOut.WriteAttributeString("id", ioDevices[7].ID.ToString());
            //    xmlOut.WriteAttributeString("name", ioDevices[7].Name);
            //    xmlOut.WriteAttributeString("deviceID", ioDevices[7].DeviceID.ToString());
            //    xmlOut.WriteAttributeString("deviceType", ioDevices[7].DeviceType.ToString());
            //    xmlOut.WriteAttributeString("deviceModel", ioDevices[7].DeviceModel.ToString());
            //    xmlOut.WriteAttributeString("commType", ioDevices[7].CommType.ToString());
            //    xmlOut.WriteAttributeString("comPort", ioDevices[7].ComPort);
            //    xmlOut.WriteAttributeString("baudRate", ioDevices[7].BaudRate.ToString());
            //    xmlOut.WriteAttributeString("ioNormalState", ioDevices[7].NormalState.ToString());
            //    xmlOut.WriteAttributeString("description", ioDevices[7].Description);
            //    xmlOut.WriteEndElement();
            //    #endregion

            //    xmlOut.WriteEndElement();

            //    // close file
            //    xmlOut.Close();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //    logger.Error(ex);
            //}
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
                    timerNDKM = Convert.ToInt32(xmlIn.GetAttribute("timerNDKM"));
                    if (timerNDKM == 0)
                        timerNDKM = 300;
                    string jsonString = xmlIn.GetAttribute("jsonLuaChonCamera");

                    if (jsonString != "")
                        jsonLuaChonCamera = JsonConvert.DeserializeObject<JsonLuaChonCamera>(jsonString);
                    else
                        jsonLuaChonCamera = new JsonLuaChonCamera();

                    jsonString = xmlIn.GetAttribute("jsonLuaChonIODevice");
                    if (jsonString != "")
                        jsonLuaChonIODevice = JsonConvert.DeserializeObject<JsonLuaChonIODevice>(jsonString);
                    else
                        jsonLuaChonIODevice = new JsonLuaChonIODevice();

                    isIO = Convert.ToBoolean(xmlIn.GetAttribute("isIO"));
                    isSMS = Convert.ToBoolean(xmlIn.GetAttribute("isSMS"));
                    isEmail = Convert.ToBoolean(xmlIn.GetAttribute("isEmail"));

                    CheDoXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("CheDoXoaDuLieu"));
                    soNgayTuDongXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("soNgayTuDongXoaDuLieu"));
                    if (soNgayTuDongXoaDuLieu < 6)
                        soNgayTuDongXoaDuLieu = 6;
                    dungLuongXoaTran = Convert.ToInt16(xmlIn.GetAttribute("dungLuongXoaTran"));
                    isNhanDangNhieuKM = Convert.ToBoolean(xmlIn.GetAttribute("isNhanDangNhieuKM"));
                    thoiGianGiuMoCua = Convert.ToInt32(xmlIn.GetAttribute("thoiGianGiuMoCua"));
                    apiFaceIP = xmlIn.GetAttribute("apiFaceIP");
                    apiFacePort = Convert.ToInt32(xmlIn.GetAttribute("apiFacePort"));
                    apiFaceKey = xmlIn.GetAttribute("apiFaceKey");
                    vlcLink = xmlIn.GetAttribute("vlcLink");
                    isMayNoiBoCATP = Convert.ToBoolean(xmlIn.GetAttribute("isMayNoiBoCATP"));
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
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống!!!.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                xmlOut.WriteAttributeString("isIO", isIO.ToString());
                xmlOut.WriteAttributeString("isSMS", isSMS.ToString());
                xmlOut.WriteAttributeString("isEmail", isEmail.ToString());

                xmlOut.WriteAttributeString("isLockMaxMinProgram", isLockMaxMinProgram.ToString());
                xmlOut.WriteAttributeString("isKhoiDongLaiPMLuc0Gio", isKhoiDongLaiPMLuc0Gio.ToString());
                xmlOut.WriteAttributeString("timerNDKM", timerNDKM.ToString());
                xmlOut.WriteAttributeString("jsonLuaChonCamera", JsonConvert.SerializeObject(jsonLuaChonCamera, Newtonsoft.Json.Formatting.Indented));
                xmlOut.WriteAttributeString("jsonLuaChonIODevice", JsonConvert.SerializeObject(jsonLuaChonIODevice, Newtonsoft.Json.Formatting.Indented));
                xmlOut.WriteAttributeString("CheDoXoaDuLieu", CheDoXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("soNgayTuDongXoaDuLieu", soNgayTuDongXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran", dungLuongXoaTran.ToString());
                xmlOut.WriteAttributeString("isNhanDangNhieuKM", isNhanDangNhieuKM.ToString());
                xmlOut.WriteAttributeString("thoiGianGiuMoCua", thoiGianGiuMoCua.ToString());
                xmlOut.WriteAttributeString("apiFaceIP", apiFaceIP);
                xmlOut.WriteAttributeString("apiFacePort", apiFacePort.ToString());
                xmlOut.WriteAttributeString("apiFaceKey", apiFaceKey);
                xmlOut.WriteAttributeString("vlcLink", vlcLink);
                xmlOut.WriteAttributeString("isMayNoiBoCATP", isMayNoiBoCATP.ToString());
                xmlOut.WriteEndElement();

                // remember login node
                xmlOut.WriteStartElement("RememberLogin");
                xmlOut.WriteAttributeString("rememberLogin", rememberLogin.ToString());
                xmlOut.WriteAttributeString("login", login);
                xmlOut.WriteAttributeString("password", password);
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
                DataTable dt = Repo.Options.GetTable();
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
                    thongTinMQTTServer = JsonConvert.DeserializeObject<MQTTCauHinh>(dtr["mqtt_server_json"].ToString());

                    list_SQL = dtr["alert_handling_notes_json"].ToString();
                    dsGhiChuXuLyCanhBao = JsonConvert.DeserializeObject<List<string>>(list_SQL);

                    gioiHanLicenseCam = Convert.ToInt32(dtr["camera_license_limit"].ToString());

                    minChieuRongKMPhatHien = Convert.ToInt32(dtr["min_face_detect_width"].ToString());
                    maxChieuRongKMPhatHien = Convert.ToInt32(dtr["max_face_detect_width"].ToString());

                    isKhoaAdamKhiKhongCoSuKien = Convert.ToBoolean(dtr["is_lock_adam_when_no_event"].ToString());
                    isLuuFileAnhTruocKhiNhanDang = Convert.ToBoolean(dtr["is_save_image_before_recognition"].ToString());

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
                    isHienKemAnhDangKy = Convert.ToBoolean(dtr["is_show_registered_image"].ToString());
                    isDatNguongRiengChoMatRoNet = Convert.ToBoolean(dtr["is_separate_threshold_for_clear_face"].ToString());
                    doRongKMNguong2 = Convert.ToInt32(dtr["face_width_threshold2"].ToString());
                    isFaceEmotion = Convert.ToBoolean(dtr["is_emotion"].ToString());
                    isFaceKhauTrangKinhRau = Convert.ToBoolean(dtr["is_mask_glasses_beard"].ToString());

                    isHienMauDoiTuongCanhBao = Convert.ToBoolean(dtr["is_show_alert_color"].ToString());
                    thoiGianHienCanhBaoPopup = Convert.ToInt32(dtr["alert_countdown_seconds"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tbl_options: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string luuDSGhiChuXuLyCanhBao = JsonConvert.SerializeObject(dsGhiChuXuLyCanhBao, Newtonsoft.Json.Formatting.Indented);

                var cols = new Dictionary<string, object>
                {
                    { "page_record_count", soBanGhiPhanTrang },
                    { "page_face_count", soKhuonMatPhanTrang },
                    { "departments_json", luuDSPhongBan },
                    { "positions_json", luuDSChucVu },
                    { "groups_json", luuDSNhom },
                    { "locations_json", luuDSDiaDiem },
                    { "alert_handling_notes_json", luuDSGhiChuXuLyCanhBao },
                    { "min_face_detect_width", minChieuRongKMPhatHien },
                    { "max_face_detect_width", maxChieuRongKMPhatHien },
                    { "group_merge_seconds", tgGomNhom },
                    { "is_save_face_without_feature", isLuuKMKhongCoDacTrung },
                    { "min_score_threshold", nguongScoreThapNhat },
                    { "max_score_threshold", nguongScoreCaoNhat },
                    { "elasticsearch_result_limit", ghKetQuaTrongElasticSearch },
                    { "face_search_retention_months", soThangLuuDuLieuFaceSearch },
                    { "match_trackbar_threshold", nguongChonTrackbarDoiChieu },
                    { "match_trackbar_threshold2", nguongChonTrackbarDoiChieu2 },
                    { "is_group_similar_match", isGomNhomDoiChieuGiong },
                    { "is_group_different_match", isGomNhomDoiChieuKhac },
                    { "different_match_group_score_limit", diemGHGomNhomDoiChieuKhac },
                    { "is_age_gender", isTuoiGioiTinh },
                    { "is_show_registered_image", isHienKemAnhDangKy },
                    { "is_separate_threshold_for_clear_face", isDatNguongRiengChoMatRoNet },
                    { "face_width_threshold2", doRongKMNguong2 },
                    { "is_show_alert_color", isHienMauDoiTuongCanhBao },
                    { "is_emotion", isFaceEmotion },
                    { "is_mask_glasses_beard", isFaceKhauTrangKinhRau },
                    { "alert_countdown_seconds", thoiGianHienCanhBaoPopup },
                };
                if (!Try(() => { Repo.Options.Update(cols); return true; }))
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
                if (!Try(() => { Repo.Options.Touch(GetDateTimeFromServer(), true); return true; }))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        public void UpdateCapNhapThongTinBS()
        {
            try
            {
                Try(() => { Repo.Options.Touch(GetDateTimeFromServer(), true); return true; });
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }


        #endregion

        // Điểm giám sát (cũ tblDiemGiamSat, nay gộp vào tbl_monitoring_points). Các thuộc tính chỉ có ở bảng cũ (LoaiGiamSat, LoiGiamSat, ThanhPhoTinh, TenMayBatViPham) để mặc định.
        private void NapDiemGiamSat(DiemGiamSatCollection diemGiamSats)
        {
            try
            {
                diemGiamSats.Clear();
                foreach (MonitoringPointRecord p in Repo.Points.GetAll().OrderBy(x => x.Id))
                {
                    DiemGiamSat d = new DiemGiamSat();
                    d.ID = (int)p.Id;
                    d.MaSoDiemGS = p.PointCode;
                    d.MoTaDiemGS = p.Description ?? "";
                    d.MaSoHuongGS = p.DirectionCode;
                    d.MoTaHuongGS = p.DirectionDescription ?? "";
                    d.DonViQuanLy = p.ManagingUnit ?? "";
                    d.KinhDo = p.Longitude ?? "";
                    d.ViDo = p.Latitude ?? "";
                    d.IPMayVMS = p.VmsIp ?? "";
                    d.GhiChu = p.Note ?? "";
                    d.IPDiemGiamSat = p.PointIp ?? "";
                    d.ThuMucLuuAnh = p.ImageFolder ?? "";
                    d.ToaDoGPS = p.GpsCoordinates ?? "";
                    d.CoChuGPS = p.HasGpsText;
                    d.IPMayXuLy = p.ProcessingIp ?? "";
                    int donViKhaiThac;
                    int.TryParse(p.OperatingUnit, out donViKhaiThac);
                    d.DonViKhaiThac = donViKhaiThac;
                    diemGiamSats.Add(d);
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
            }
        }

        public void LoadDiemGiamSat_GiaoThong(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            NapDiemGiamSat(diemGiamSats_GiaoThong);
        }

        public void LoadDiemGiamSat_AnNinh(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            NapDiemGiamSat(diemGiamSats_GiaoThong);
        }


        #region Load Company Info
        public void LoadCompanyInfo()
        {
            try
            {
                DataTable dt = Repo.Company.GetTable();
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

            if (Try(() => { Repo.Company.Update(companyName1, companyAddress1, tel, website1, logoCompanyByte, companyNameReport1, companyAddressReport1); return true; }))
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
                    if (xmlIn.Name != "IPMayXuLyKM")
                        throw new ApplicationException("IPMayXuLyKM node not found!");

                    ipMayXuLyKhuonMat = xmlIn.GetAttribute("ipMayXuLyKM");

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
            var checkDb = new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword });
            string checkError;
            ret = checkDb.Ping(out checkError);
            if (!ret)
                StaticPool.SaveToLogFile("CheckDatabaseConnection lỗi: " + checkError); // ghi nguyên nhân thật vào log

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
        // RBAC: Role (tên cũ) = Vai trò (tbl_roles). Mỗi người dùng có đúng 1 vai trò (tbl_user_roles) và
        // quyền của người dùng = quyền của vai trò (tbl_role_permissions), KHÔNG chỉnh riêng cho từng người dùng.
        // Các trường quyền kiểu cũ trong User/Role (QuanLyNhanVien = "Xem=True;Them=True;..." ...)
        // vẫn được giữ để các form không phải đổi; chúng được tính từ mã quyền ở tbl_permissions.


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

        static HashSet<string> PermissionCodes(Role n)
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

        static void ApplyPermissions(Role n, HashSet<string> p)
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

        #region nhom user load từ DB_AnNinh

        public int nextRoleId = 0;
        public void LoadRoles()
        {
            roles.Clear();
            try
            {
                foreach (RoleRecord r in Repo.Rbac.GetRoles())
                {
                    Role role = new Role();
                    role.ID = r.Id;
                    role.RoleName = r.Name;
                    role.GhiChu = r.Description ?? "";
                    ApplyPermissions(role, r.Permissions);

                    roles.Add(role);
                    nextRoleId = role.ID + 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table Role: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }

        public void DisplayRoles(DataGridView dataGridView, string currentRoleName)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 1;
                dataGridView.Rows.Add(i.ToString(), StaticPool.language != "en-US" ? "TẤT CẢ" : "ALL", "");
                foreach (RoleRecord r in Repo.Rbac.GetRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    dataGridView.Rows.Add(i.ToString(), r.Name, r.Description ?? "");

                    if (r.Name == currentRoleName)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table Role: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }
        public void DisplayRoles(ComboBox cbxRole)
        {
            try
            {
                cbxRole.Items.Clear();
                foreach (RoleRecord r in Repo.Rbac.GetRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                    cbxRole.Items.Add(r.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table Role: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }

        public bool AddRole(Role role)
        {
            try
            {
                int newId = Repo.Rbac.AddRole(role.RoleName, role.GhiChu, PermissionCodes(role));
                if (newId > 0)
                {
                    role.ID = newId;
                    roles.Add(role);
                    nextRoleId = role.ID + 1;

                    string mota = "Thêm vai trò mới " + role.RoleName;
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

        public bool EditRole(Role role, Role roleNew)
        {
            // tên/ghi chú lấy từ roleNew, quyền lấy từ role (giữ đúng ngữ nghĩa cũ)
            if (Try(() => { Repo.Rbac.UpdateRole(role.ID, roleNew.RoleName, roleNew.GhiChu, PermissionCodes(role)); return true; }))
            {
                role = roleNew;
                string mota = "Sửa vai trò " + role.RoleName;
                MainForm.configs.GhiLog(mota);

                return true;
            }

            return false;
        }

        public bool DeleteRole(Role role)
        {
            if (role == roles.GetRoleById(currentUser.RoleId))
            {
                MessageBox.Show("Không thể xóa Vai trò đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("Bạn có thực sự muốn xóa Vai trò này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (Try(() => Repo.Rbac.DeleteRole(role.ID)))
                    {
                        roles.Remove(role);
                        string mota = "Xóa vai trò " + role.RoleName;
                        MainForm.configs.GhiLog(mota);

                        return true;
                    }

                }
            }
            return false;
        }

        public bool DeleteUsersOfRole(int roleId)
        {
            return Try(() => { Repo.Rbac.DeleteUsersOfRole(roleId); return true; });
        }

        // chuyển toàn bộ người dùng của vai trò cũ sang vai trò mới (dùng khi xóa vai trò)
        public bool MoveUsersToRole(int oldRoleId, int newRoleId)
        {
            return Try(() => { Repo.Rbac.MoveUsers(oldRoleId, newRoleId); return true; });
        }

        #endregion

        #region user load từ DB_AnNinh
        // Current User
        public User currentUser = null;

        // Load Users
        public int nextUserID = 0;
        public void LoadUsers()
        {
            LoadRoles();

            users.Clear();
            try
            {
                foreach (UserRecord r in Repo.Rbac.GetUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = CryptorEngine.Decrypt(r.Login, true);
                    user.Password = CryptorEngine.Decrypt(r.PasswordHash, true);
                    user.RoleId = r.RoleId;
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
                foreach (UserRecord r in Repo.Rbac.GetUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    Role nhom = roles.GetRoleById(r.RoleId);
                    string login = CryptorEngine.Decrypt(r.Login, true);
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhom != null ? nhom.RoleName : "", r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public void DisplayUsers(DataGridView dataGridView, string currentLogin, int roleId)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 0;
                foreach (UserRecord r in Repo.Rbac.GetUsersOfRole(roleId))
                {
                    i++;
                    string login = CryptorEngine.Decrypt(r.Login, true);
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, roles.GetRoleById(roleId).RoleName, r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        // Add User
        // gắn vai trò cho người dùng (1 người dùng = 1 vai trò; quyền lấy theo vai trò, không lưu riêng)
        // đồng bộ quyền đang giữ trong bộ nhớ theo vai trò của người dùng
        void SyncUserPermissions(User user)
        {
            Role nhom = roles.GetRoleById(user.RoleId);
            if (nhom != null) ApplyPermissions(user, PermissionCodes(nhom));
        }

        UserRecord ToUserRecord(User u)
        {
            return new UserRecord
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
            int newId = Try(() => Repo.Rbac.AddUser(ToUserRecord(user), user.RoleId), -1);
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
            UserRecord rec = ToUserRecord(userNew);
            rec.Id = user.ID;
            if (Try(() => { Repo.Rbac.UpdateUser(rec, userNew.RoleId); return true; }))
            {
                // quyền: lấy theo vai trò mới (giữ ngữ nghĩa cũ), nhóm: lấy từ userNew
                user.RoleId = userNew.RoleId;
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
                    if (Try(() => { Repo.Rbac.DeleteUser(user.ID); return true; }))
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
            if (Try(() => { Repo.Rbac.ChangePassword(currentUser.ID, CryptorEngine.Encrypt(newPassword, true)); return true; }))
            {
                currentUser.Password = newPassword;
                string mota = "Đổi mật khẩu " + currentUser.Name;
                MainForm.configs.GhiLog(mota);

                return true;
            }
            return false;
        }

        #endregion

        #region Nhan vien
        public void LoadNhanviens()
        {
            nhanViens.Clear();
            try
            {
                DataTable dt = Repo.Employees.GetAllTable();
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
                logger.Error(ex.ToString());   // không MessageBox: hàm này chạy cả ở luồng nền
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

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    //MessageBox.Show(response.Content);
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
                if (Try(() => Repo.Employees.SetGroup(nhanVien_Moi.ID, nhanVien_Moi.Nhom)))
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
                if (Try(() => Repo.Employees.Update(RepoMap.ToRecord(nhanVien_Moi))))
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
            if (Try(() => Repo.Employees.Delete(nhanVien.ID)))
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
        public List<string> LoadCamera()
        {
            List<string> strings = new List<string>();
            try
            {
                diemGSs.Clear();
                strings = Repo.Cameras.GetNames();
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading camera names: " + ex.Message);
            }
            return strings;
        }
        public void LoadDiemGS()
        {
            try
            {
                diemGSs.Clear();
                DataTable table = Repo.Points.GetAllTable();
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
                string ipMayXuLy = diemGiamSat.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSat.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSat.TrangThaiSuDung;


                string mota = "Thêm điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() + "--" + diemGiamSat.TenDiemGS;
                MainForm.configs.GhiLog(mota);



                var pRec = RepoMap.Point(0, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Try(() => Repo.Points.Insert(pRec) > 0))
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
                string ipMayXuLy = diemGiamSat.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSatNew.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSatNew.TrangThaiSuDung;

                var pRec = RepoMap.Point(diemGiamSat.ID, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Try(() => Repo.Points.Update(pRec)))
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

                if (Try(() => Repo.Points.Delete(diemGiamSat.ID)))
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


        #region Lịch mở cửa

        public void LoadLichMoCuas()
        {
            lichMoCuas.Clear();

            try
            {
                DataTable dt = Repo.Schedules.GetAllTable();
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
        #region vehicle
        // load vehicle, danh sách đen, đặc biệt
        public void LoadVehicle()
        {
            try
            {
                vehicles.Clear();
                DataTable table = Repo.Vehicles.GetActiveTable();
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
                if (Try(() => Repo.Vehicles.Insert(vRec) > 0))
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
                if (Try(() => Repo.Vehicles.Insert(vRec) > 0))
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
                if (Try(() => Repo.Vehicles.Update(vRec)))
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


                if (Try(() => Repo.Vehicles.Delete(vehicle.ID)))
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
                //lock (img)
                //{
                //    if (img != null && cropArea != Rectangle.Empty)
                //    {
                //        Bitmap bmp = new Bitmap(img);
                //        Bitmap bmpCrop = bmp.Clone(cropArea, img.PixelFormat);
                //        //Bitmap bmpCrop = ;
                //        if (bmpCrop != null)
                //            return bmpCrop;
                //        else return img;
                //    }
                //    else return img;
                //}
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
        public string layLinkAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 13)
                {
                    string path2 = path.Substring(13);
                    //string path2 = path.Substring(15);

                    //if (char.IsDigit(path1[0]))
                    //    path2 = path1;

                    //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    path2 = "http://" + ipMayXuLy + ":85/" + path2;
                    return path2;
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

        public string ConvertPathImageToNetworkLink(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 15)
                {
                    string path2 = path.Substring(13);

                    path2 = "http://" + ipMayXuLy + ":85/" + path2;
                    return path2;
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

        public void LoadAnhTuanTu(string imgURL, PictureBox pic)
        {
            try
            {

                bool useLoaddAsync = false;
                if (imgURL.Length > 10)
                {
                    if (isMayNoiBoCATP && imgURL.Contains(ipMayThuDuc))
                    {
                        //http://192.168.0.19:85/2024_Thang_07\04_07_2024\Cam3\134451_777_Cam3_View100ID_0_0_1BBAI.jpg
                        //public string ipMayCATP = "172.16.100.129";
                        //public string ipMayThuDuc = "172.16.120.7";
                        string path = @"D:\DuLieuAnh\" + imgURL.Substring(11 + ipMayThuDuc.Length);
                        //MessageBox.Show(path);
                        string ipMayXuLy = ipMayThuDuc;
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
                        }

                        string diaChi = "http://" + MainForm.configs.ipMayCATP + ":5500";
                        //string diaChi = "http://127.0.0.1:5500";


                        var client = new RestSharp.RestClient(diaChi);

                        client.Timeout = 6000;
                        var request = new RestSharp.RestRequest
                        {
                            Resource = "/api/taiAnhMayThuDuc",
                            Method = RestSharp.Method.POST
                        };

                        //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                        //request.RequestFormat = DataFormat.Json;

                        TaiAnhMayThuDucObject ttRequet = new TaiAnhMayThuDucObject();
                        //ttRequet.input_img_path = currentFileAnh_AI;
                        //ttRequet.input_img_path = Convert.ToBase64String(File.ReadAllBytes(currentFileAnh_AI));
                        ttRequet.fileAnhLocal = path;
                        ttRequet.tenThuMucAnh = System.IO.Path.GetDirectoryName(path);
                        ttRequet.linkAnhHttp = path2;

                        request.AddJsonBody(ttRequet);

                        var response = client.Execute(request);
                        //Configuration.logger.Information(response.Content);
                        //MessageBox.Show(response.Content);
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            if (response.Content == "ok")
                            {
                                pic.Load(path2.Replace(ipMayThuDuc, ipMayCATP));
                            }
                        }
                        else
                        {
                            pic.Image = null;
                        }
                    }
                    else
                    {
                        if (!useLoaddAsync)
                        {
                            //Configuration.logger.Information("loadanh1: " + imgURL);
                            pic.Load(imgURL);
                        }
                        else
                        {
                            pic.WaitOnLoad = false;
                            //Configuration.logger.Information("loadanh2: " + imgURL);
                            pic.LoadAsync(imgURL);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<PictureBox, object> picDaGanLog = new System.Runtime.CompilerServices.ConditionalWeakTable<PictureBox, object>();

        /// <summary>Tải ảnh nền (không chặn giao diện) và ghi log nếu tải lỗi.</summary>
        static void LoadAnhNen(PictureBox pic, string url)
        {
            object daGan;
            if (!picDaGanLog.TryGetValue(pic, out daGan))
            {
                picDaGanLog.Add(pic, new object());   // chỉ gắn handler một lần cho mỗi PictureBox
                pic.LoadCompleted += (s, e) =>
                {
                    if (e.Error != null)
                        logger.Error("Tải ảnh lỗi: " + e.Error.Message + " | " + (s as PictureBox)?.ImageLocation);
                };
            }
            pic.WaitOnLoad = false;
            pic.LoadAsync(url);
        }

        public void LoadAnh(string imgURL, PictureBox pic)
        {
            try
            {
                // tải nền, không chặn giao diện
                if (imgURL.Length > 10)
                {
                    pic.WaitOnLoad = false;
                    LoadAnhNen(pic, imgURL);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        public void LoadAnh(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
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
                        pic.WaitOnLoad = false;
                        LoadAnhNen(pic, path2);
                    }
                    else
                    {
                        pic.WaitOnLoad = false;
                        LoadAnhNen(pic, path2);
                    }
                }
                else
                {
                    pic.WaitOnLoad = false;
                    LoadAnhNen(pic, imgURL);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        public async Task hienAnhMangLan(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        //Bitmap bmp = null;
                        //path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                        //path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";

                        string path1 = path.Substring(13);
                        string path2 = path.Substring(15);

                        if (char.IsDigit(path1[0]) || path.Contains("BienSoVideo"))
                            path2 = path1;


                        //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                        path2 = "http://" + ipMayXuLy + ":85/" + path2;

                        Configuration.logger.Information(path2);
                        pic.Load(path2);                  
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

        public void LoadAnhByWebClient(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                WebClient client = new WebClient();
                Stream stream = client.OpenRead(imgURL);
                Image img = Image.FromStream(stream);

                SetImagePictureBox(pic, img);

                stream.Flush();
                stream.Close();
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
                    bmp = (Bitmap)Image.FromFile(path);

                    ////path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    ////path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";

                    //string path1 = path.Substring(13);
                    //string path2 = path.Substring(15);

                    //if (char.IsDigit(path1[0]))
                    //    path2 = path1;

                    ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    //path2 = "http://" + ipMayXuLy + ":85/" + path2;
                    ////pic.LoadAsync(path2);
                    ////MessageBox.Show(path2);
                    ////pic.Load(path2);
                    ////MessageBox.Show(path2);
                    //bmp = DownloadImage(path2, "", "");

                    ////SetImagePictureBox(pic, bmp);

                    bmp = DownloadImage(path, "", "");
                }
                return bmp;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return null;
            }
        }
        public void DownloadVideo(string url, string path, string ipMayXuLy)
        {
            try
            {
                File.Copy(url, path);
                //string path1 = url.Substring(13);
                //string path2 = url.Substring(15);

                //if (char.IsDigit(path1[0]))
                //    path2 = path1;

                ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                //path2 = "http://" + ipMayXuLy + ":85/" + path2;

                //WebRequest req = WebRequest.Create(path2);
                //req.Credentials = new System.Net.NetworkCredential("", "");
                //WebResponse response = req.GetResponse();
                //Stream stream = response.GetResponseStream();
                //using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
                //{
                //    stream.CopyTo(outputFileStream);
                //}

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }
            //return null;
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
                if (path != "" && File.Exists(path))
                {
                    dacDiemKM = File.ReadAllBytes(path);
                    //D:\DuLieuAnh\2018_Thang_02\27_02_2018\115829_996_Oto_LanSPM.Lane.jpg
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
                LoadAppSettingFile();
                LoadOptions();
                LoadUsers();
                LoadNhanviens();
                LoadCompanyInfo();
                LoadLichMoCuas();
                LoadDiemGS();
                LoadTuKyThuat();
                LoadMayTinhGiamSat();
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


        public void DisplaySummary(DataGridView dataGridView, DataTable dt, string gioBatDau, string gioKetThuc)
        {
            try
            {
                dataGridView.SafeInvoke(d => d.DataSource = null);

                if (dt != null)
                {
                    int n = dt.Rows.Count;
                    if (n > 0)
                    {
                        DataColumn column_Stt = new DataColumn();
                        column_Stt.ColumnName = "SrNo";
                        column_Stt.AutoIncrement = true;
                        column_Stt.AutoIncrementSeed = 1;
                        column_Stt.AutoIncrementStep = 1;
                        dt.Columns.Add(column_Stt);

                        DataColumn column_Date = new DataColumn();
                        column_Date.ColumnName = "Ngay1";
                        dt.Columns.Add(column_Date);

                        DataColumn column_GioDen = new DataColumn();
                        column_GioDen.ColumnName = "GioDen1";
                        dt.Columns.Add(column_GioDen);

                        DataColumn column_GioVe = new DataColumn();
                        column_GioVe.ColumnName = "GioVe1";
                        dt.Columns.Add(column_GioVe);

                        DataColumn column_TongThoiGian = new DataColumn();
                        column_TongThoiGian.ColumnName = "TongThoiGian";
                        dt.Columns.Add(column_TongThoiGian);

                        DataColumn column_DiMuon = new DataColumn();
                        column_DiMuon.ColumnName = "DiMuon";
                        dt.Columns.Add(column_DiMuon);

                        DataColumn column_VeSom = new DataColumn();
                        column_VeSom.ColumnName = "VeSom";
                        dt.Columns.Add(column_VeSom);

                        for (int i = 0; i < n; i++)
                        {
                            dt.Rows[i]["SrNo"] = i + 1;

                            DateTime ngay = Convert.ToDateTime(dt.Rows[i]["Ngay"].ToString());
                            dt.Rows[i]["Ngay1"] = ngay.ToString("dd/MM/yyyy");

                            DateTime startTime = Convert.ToDateTime(ngay.ToString("yyyy/MM/dd") + " " + gioBatDau + ":01");
                            DateTime endTime = Convert.ToDateTime(ngay.ToString("yyyy/MM/dd") + " " + gioKetThuc + ":01");

                            DateTime gioDen = Convert.ToDateTime(dt.Rows[i]["GioDen"].ToString());
                            dt.Rows[i]["GioDen1"] = gioDen.ToString("HH:mm:ss");
                            if (gioDen > startTime)
                                dt.Rows[i]["DiMuon"] = gioDen.Subtract(startTime).ToString(@"hh\:mm\:ss");// String.Format("{0}:{1}", t.Hours, t.Minutes);
                            else
                                dt.Rows[i]["DiMuon"] = "";

                            DateTime gioVe = Convert.ToDateTime(dt.Rows[i]["GioVe"].ToString());
                            dt.Rows[i]["GioVe1"] = gioVe.ToString("HH:mm:ss");
                            if (gioVe < endTime)
                                dt.Rows[i]["VeSom"] = endTime.Subtract(gioVe).ToString(@"hh\:mm\:ss"); //String.Format("{0}:{1}", t.Hours, t.Minutes);
                            else
                                dt.Rows[i]["VeSom"] = "";

                            dt.Rows[i]["TongThoiGian"] = gioVe.Subtract(gioDen).ToString(@"hh\:mm\:ss"); //String.Format("{0}:{1}", t.Hours, t.Minutes);
                        }

                        dataGridView.SafeInvoke(d => d.AutoGenerateColumns = false);
                        dataGridView.SafeInvoke(d => d.DataSource = dt);
                        dataGridView.SafeInvoke(d => d.Columns[0].DataPropertyName = "SrNo");
                        dataGridView.SafeInvoke(d => d.Columns[1].DataPropertyName = "TenNhanVien");
                        dataGridView.SafeInvoke(d => d.Columns[2].DataPropertyName = "PhongBan");
                        dataGridView.SafeInvoke(d => d.Columns[3].DataPropertyName = "Ngay1");
                        dataGridView.SafeInvoke(d => d.Columns[4].DataPropertyName = "GioDen1");
                        dataGridView.SafeInvoke(d => d.Columns[5].DataPropertyName = "Giove1");
                        dataGridView.SafeInvoke(d => d.Columns[6].DataPropertyName = "TongThoiGian");
                        dataGridView.SafeInvoke(d => d.Columns[7].DataPropertyName = "DiMuon");
                        dataGridView.SafeInvoke(d => d.Columns[8].DataPropertyName = "VeSom");
                    }

                    dt.Dispose();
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
        }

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

        public int MatchingThresholdFromString(string value)
        {
            double p = Math.Log10(Math.Max(double.Epsilon, Math.Min(1, double.Parse(value.Replace(CultureInfo.CurrentCulture.NumberFormat.PercentSymbol, "")) / 100)));
            return Math.Max(0, (int)Math.Round(-12 * p));
        }

        // Ham goi HTTP Get len server
        public string sendGet(string uri)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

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

        public Image RotateImage(Image img, float rotationAngle)
        {
            //create an empty Bitmap image
            Bitmap bmp = new Bitmap(img.Width, img.Height);

            //turn the Bitmap into a Graphics object
            Graphics gfx = Graphics.FromImage(bmp);

            //now we set the rotation point to the center of our image
            gfx.TranslateTransform((float)bmp.Width / 2, (float)bmp.Height / 2);

            //now rotate the image
            gfx.RotateTransform(rotationAngle);

            gfx.TranslateTransform(-(float)bmp.Width / 2, -(float)bmp.Height / 2);

            //set the InterpolationMode to HighQualityBicubic so to ensure a high
            //quality image once it is transformed to the specified size
            gfx.InterpolationMode = InterpolationMode.HighQualityBicubic;

            //now draw our new image onto the graphics object
            gfx.DrawImage(img, new Point(0, 0));

            //dispose of our Graphics object
            gfx.Dispose();

            //return the image
            return bmp;
        }

        #region mã hoá đồng bộ với Nodejs
        public string Encrypt(string toEncrypt)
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

        public string Decrypt(string toDecrypt)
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

        public string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        public List<string> LoadTenCamAnNinh()
        {
            List<string> listTen = new List<string>();
            try
            {
                foreach (MonitoringPointRecord p in Repo.Points.GetAll().OrderBy(x => x.Id))
                    listTen.Add(p.Description ?? "");
            }
            catch (Exception ex)
            {
                logger.Information(ex.ToString());
            }
            return listTen;
        }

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
        public static string View100Server_Cam = "192.168.10.2";
        public async void MoVideoTuView100(double deltatime, string fileVideo, int idGiamSat = -1)
        {
            try
            {
                string ipView100 = View100Server_Cam;
                if (idGiamSat >= 0)
                {
                    var diemGs = diemGSs.GetDiemGiamSatByID(idGiamSat);
                    if (diemGs != null)
                    {
                        ipView100 = diemGs.IPMayVMS;
                    }
                }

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
        public async Task<bool> CheckFileExistsAsync(string url)
        {
            var client = new RestClient(url);
            var request = new RestRequest(Method.HEAD);

            try
            {
                var response = await client.ExecuteAsync(request);
                return response.IsSuccessful && response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception)
            {
                // Handle exception (e.g., network error)
                return false;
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

        #region MQTT_Subcriber
        public void StartMQTT_Subcriber()
        {
            try
            {
                StopMQTT_Subcriber();
                Configuration.logger.Information("start MQTT " + MainForm.configs.thongTinMQTTServer.serverIP.ToString());
                MainForm.configs.mqtt_Subscriber.ServerIP = MainForm.configs.thongTinMQTTServer.serverIP;

                MainForm.configs.mqtt_Subscriber.serverPort = MainForm.configs.thongTinMQTTServer.serverPort;//1883;
                MainForm.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;
                MainForm.configs.mqtt_Subscriber.Start();

                MainForm.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/BienSo");
                MainForm.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/AnNinh");
                MainForm.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/KhuonMat");
                MainForm.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/Cam");

                MainForm.configs.mqtt_Subscriber_Device.ServerIP = MainForm.configs.thongTinMQTTServer.serverIP;
                MainForm.configs.mqtt_Subscriber_Device.serverPort = MainForm.configs.thongTinMQTTServer.serverPort;//1883;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }
        public void StopMQTT_Subcriber()
        {
            MainForm.configs.mqtt_Subscriber.NewAIEvent -= Mqtt_Subscriber_NewAIEvent;
            MainForm.configs.mqtt_Subscriber.Stop();
        }

        public Queue listBienSosBCCapNhat = new Queue();
        public Queue listKhuonMatsBCCapNhat = new Queue();
        public Queue listAnNinhsBCCapNhat = new Queue();
        public Queue listImage = new Queue();

        public bool isKhuonMatBCCapNhat = true;
        public bool isBienSoBCCapNhat = true;
        public bool isAnNinhBCCapNhat = true;
        public Queue listBienSosBCCapNhatBanDoSo = new Queue();
        public Queue listKhuonMatsBCCapNhatBanDoSo = new Queue();
        public Queue listAnNinhsBCCapNhatBanDoSo = new Queue();
        public bool isKhuonMatBCCapNhatBanDoSo = true;
        public bool isBienSoBCCapNhatBanDoSo = true;
        public bool isAnNinhBCCapNhatBanDoSo = true;

        public Int64 CountBienSoTucThoi = 0;
        public List<ObjectResponseLuuLuongSearch> listLuuLuongTucThois = new List<ObjectResponseLuuLuongSearch>();
        private void Mqtt_Subscriber_NewAIEvent(object sender, string topic, string data)
        {
            try
            {
                if (isDangChayBaoCaoCapNhat)
                {
                    if (topic == "STM_AnNinh/KhuonMat")
                    {
                        if (isKhuonMatBCCapNhat)
                            listKhuonMatsBCCapNhat.Enqueue(data);
                    }
                    else if (topic == "STM_AnNinh/BienSo")
                    {
                        if (isBienSoBCCapNhat)
                        {
                            listBienSosBCCapNhat.Enqueue(data);
                        }
                    }
                    //else if (topic == "DanhNhau" || topic == "DamDong" || topic == "VuKhi" || topic == "Nga" || topic == "KhoiChay" || topic == "CamChe" || topic == "TaiNan" || topic == "VungCam")
                    else if (topic == "STM_AnNinh/AnNinh")
                    {
                        if (isAnNinhBCCapNhat)
                            listAnNinhsBCCapNhat.Enqueue(data);
                    }

                    else if (topic == "STM_AnNinh/Cam")
                    {
                        listImage.Enqueue(data);
                    }
                }

                //if (isDangChayBaoCaoCapNhatBanDoSo)
                //{
                //    if (topic == "KhuonMatCanhBao")
                //    {
                //        if (isKhuonMatBCCapNhatBanDoSo)
                //            listKhuonMatsBCCapNhatBanDoSo.Enqueue(data);
                //    }
                //    else if (topic == "BienSoCanhBao")
                //    {
                //        if (isBienSoBCCapNhatBanDoSo)
                //        {
                //            listBienSosBCCapNhatBanDoSo.Enqueue(data);
                //        }
                //    }
                //    //else if (topic == "DanhNhau" || topic == "DamDong" || topic == "VuKhi" || topic == "Nga" || topic == "KhoiChay" || topic == "CamChe" || topic == "TaiNan" || topic == "VungCam")
                //    else
                //    {
                //        if (isAnNinhBCCapNhatBanDoSo)
                //            listAnNinhsBCCapNhatBanDoSo.Enqueue(data);
                //    }
                //}

                //if (isDangChayBaoCaoBieuDo)
                //{
                //    if (topic == "CountBienSoTucThoi")
                //    {
                //        Int64.TryParse(data, out CountBienSoTucThoi);
                //    }
                //    else if (topic == "CountLuuLuongTucThoiTatCa")
                //    {
                //        listLuuLuongTucThois = JsonConvert.DeserializeObject<List<ObjectResponseLuuLuongSearch>>(data);
                //    }
                //}
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        //public string ipMayCATP = "172.16.100.129";
        ////public string ipMayCATP = "192.168.0.19";
        //public string ipMayThuDuc = "172.16.120.7";
        public string ipMayCATP = "127.0.0.1";
        //public string ipMayCATP = "192.168.0.19";
        public string ipMayThuDuc = "127.0.0.1";
        public async Task hienAnh(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        if (isMayNoiBoCATP && ipMayXuLy != ipMayThuDuc)
                        {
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
                            }

                            string diaChi = "http://" + MainForm.configs.ipMayCATP + ":5500";
                            var client = new RestSharp.RestClient(diaChi);
                         
                            client.Timeout = 6000;
                            var request = new RestSharp.RestRequest
                            {
                                Resource = "/api/taiAnhMayThuDuc",
                                Method = RestSharp.Method.POST
                            };

                            TaiAnhMayThuDucObject ttRequet = new TaiAnhMayThuDucObject();
                            //ttRequet.input_img_path = currentFileAnh_AI;
                            //ttRequet.input_img_path = Convert.ToBase64String(File.ReadAllBytes(currentFileAnh_AI));
                            ttRequet.fileAnhLocal = path;
                            ttRequet.tenThuMucAnh = System.IO.Path.GetDirectoryName(path);
                            ttRequet.linkAnhHttp = path2;
                            //Configuration.logger.Information(JsonConvert.SerializeObject(ttRequet, Newtonsoft.Json.Formatting.Indented));
                            request.AddJsonBody(ttRequet);

                            var response = client.Execute(request);
                            //Configuration.logger.Information(response.Content);
                            //MessageBox.Show(response.Content);
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {                           
                                if (response.Content == "ok")
                                {
                                    pic.Load(path2.Replace(ipMayThuDuc, ipMayCATP));
                                }
                            }
                            else
                            {                       
                                pic.Image = null;
                            }
                        }
                        else
                        {                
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
                            //}
                            //MessageBox.Show(path2);
                            //bmp = DownloadImage(path2, "", "");

                            //SetImagePictureBox(pic, bmp);

                            //pic.Load(path);
                        }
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
