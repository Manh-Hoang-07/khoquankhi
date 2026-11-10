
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
        public IConnection databaseConnection = null;
        public IConnection databaseConnection_Cam = null;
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
        public static string databaseServerName = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public static string databaseName = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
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
        public NhomUserCollection nhomUsers = new NhomUserCollection();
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
                frm.Message = "Lỗi kết nối tới CSDL AN NINH";
                frm.ShowDialog();

                Application.Exit();
            }

            LoadOEMinfo();
            CheckLocalReport();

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
                frmMessage frm = new frmMessage();
                frm.Message = "Lỗi kết nối tới CSDL ViewPro";
                frm.ShowDialog();

                Application.Exit();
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
            try
            {
                DataTable dt = MainForm.configs.databaseConnection.GetTable("SELECT GETDATE() AS CurrentDateTime");
                if (dt != null && dt.Rows.Count == 1)
                {
                    dateTime = Convert.ToDateTime(dt.Rows[0]["CurrentDateTime"].ToString());
                }
            }
            catch
            {
                return dateTime;
            }


            return dateTime;
        }

        public bool IsColumnExist(string columnName, string tableName)
        {
            return databaseConnection.IsColumnExist(columnName, tableName);
        }

        public bool IsTableExist(string tableName)
        {
            return databaseConnection.IsTableExist(tableName);
        }

        #endregion

        #region Tủ kỹ thuật
        public void LoadTuKyThuat()
        {
            try
            {
                tuKyThuats.Clear();
                string commandString = "select * from tblTuKyThuat order by ID";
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

                                TuKyThuatObject tuKyThuat = new TuKyThuatObject();
                                tuKyThuat.ID = Convert.ToInt32(dtr["ID"].ToString());
                                tuKyThuat.MaTu = Convert.ToInt16(dtr["MaTu"].ToString());
                                tuKyThuat.ViTri = dtr["ViTri"].ToString();

                                tuKyThuat.IPIOAdam = dtr["IPIOAdam"].ToString();
                                tuKyThuat.TenBoBaoDong1 = dtr["TenBoBaoDong1"].ToString();
                                tuKyThuat.InputIOBaoDong1 = Convert.ToInt32(dtr["InputIOBaoDong1"].ToString());
                                tuKyThuat.TenBoBaoDong2 = dtr["TenBoBaoDong2"].ToString();
                                tuKyThuat.InputIOBaoDong2 = Convert.ToInt32(dtr["InputIOBaoDong2"].ToString());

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
        #endregion

        #region Máy tính giám sát
        public void LoadMayTinhGiamSat()
        {
            try
            {
                mayTinhs.Clear();
                string commandString = "select * from tblMayTinhGiamSat order by ID";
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
                    thongTinMQTTServer = JsonConvert.DeserializeObject<MQTTCauHinh>(dtr["ThongTinMQTTServer"].ToString());

                    list_SQL = dtr["ListGhiChuXuLyCanhBao"].ToString();
                    dsGhiChuXuLyCanhBao = JsonConvert.DeserializeObject<List<string>>(list_SQL);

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
                    isHienKemAnhDangKy = Convert.ToBoolean(dtr["IsHienKemAnhDangKy"].ToString());
                    isDatNguongRiengChoMatRoNet = Convert.ToBoolean(dtr["IsDatNguongRiengChoMatRoNet"].ToString());
                    doRongKMNguong2 = Convert.ToInt32(dtr["DoRongKMNguong2"].ToString());
                    isFaceEmotion = Convert.ToBoolean(dtr["IsCamXuc"].ToString());
                    isFaceKhauTrangKinhRau = Convert.ToBoolean(dtr["IsKhauTrangKinhRau"].ToString());

                    isHienMauDoiTuongCanhBao = Convert.ToBoolean(dtr["IsHienMauDoiTuongCanhBao"].ToString());
                    thoiGianHienCanhBaoPopup = Convert.ToInt32(dtr["TGDemNguocCB"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tblOption: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                if (!ExecuteCommand("update tblOption set " +
                    "SoBanGhiPhanTrang = " + soBanGhiPhanTrang + ", " +
                    "SoKhuonMatPhanTrang = " + soKhuonMatPhanTrang + " , " +
                    "ListPhongBan = N'" + luuDSPhongBan + "', " +
                    "ListChucVu = N'" + luuDSChucVu + "', " +
                    "ListNhom = N'" + luuDSNhom + "', " +
                    "ListDiaDiem = N'" + luuDSDiaDiem + "', " +
                    "ListGhiChuXuLyCanhBao = N'" + luuDSGhiChuXuLyCanhBao + "', " +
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
                    "IsHienMauDoiTuongCanhBao = '" + isHienMauDoiTuongCanhBao + "', " +
                    "IsCamXuc = '" + isFaceEmotion + "', " +
                    "IsKhauTrangKinhRau = '" + isFaceKhauTrangKinhRau + "', " +
                    "TGDemNguocCB = " + thoiGianHienCanhBaoPopup + " where ID = 0"))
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
                if (!ExecuteCommand("update tblOption set ThoiGianCoUpdate = '" + GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "' where ID = 0"))
                {
                    //MessageBox.Show("Có lỗi lưu dữ liệu");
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
                if (!databaseConnection.ExecuteCommand("update tblOption set ThoiGianCoUpdate = '" + GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "' where ID = 0"))
                {
                    //MessageBox.Show("Có lỗi lưu dữ liệu");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }


        #endregion

        public void LoadDiemGiamSat_GiaoThong(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            try
            {
                diemGiamSats_GiaoThong.Clear();

                string commandString = "select * from tblDiemGiamSat order by ID";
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

                                DiemGiamSat diemGiamSat = new DiemGiamSat();
                                diemGiamSat.ID = Convert.ToInt32(dtr["ID"].ToString());
                                diemGiamSat.LoaiGiamSat = Convert.ToInt32(dtr["LoaiGiamSat"].ToString());
                                diemGiamSat.LoiGiamSat = dtr["LoiGiamSat"].ToString();
                                diemGiamSat.MaSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                                diemGiamSat.MoTaDiemGS = dtr["MoTaDiemGS"].ToString();
                                diemGiamSat.MaSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                                diemGiamSat.MoTaHuongGS = dtr["MoTaHuongGS"].ToString();
                                diemGiamSat.ThanhPhoTinh = dtr["ThanhPhoTinh"].ToString();
                                diemGiamSat.DonViQuanLy = dtr["DonViQuanLy"].ToString();
                                diemGiamSat.TenMayBatViPham = dtr["TenMayBatViPham"].ToString();
                                diemGiamSat.KinhDo = dtr["KinhDo"].ToString();
                                diemGiamSat.ViDo = dtr["ViDo"].ToString();
                                diemGiamSat.IPMayVMS = dtr["IPMayVMS"].ToString();

                                //if (dtr["AnhBanDo"] != DBNull.Value)
                                //{
                                //    diemGiamSat.AnhBanDo = SilverSea.AccessControl.ByteUntils.GetImage((byte[])dtr["AnhBanDo"]);
                                //}
                                //else
                                //    diemGiamSat.AnhBanDo = Image.FromFile("map.png");

                                diemGiamSat.GhiChu = dtr["GhiChu"].ToString();
                                diemGiamSat.IPDiemGiamSat = dtr["IPDiemGiamSat"].ToString();
                                diemGiamSat.ThuMucLuuAnh = dtr["ThuMucLuuAnh"].ToString();
                                diemGiamSat.ToaDoGPS = dtr["ToaDoGPS"].ToString();
                                diemGiamSat.CoChuGPS = Convert.ToInt32(dtr["CoChuGPS"].ToString());
                                diemGiamSat.IPMayXuLy = dtr["IPMayXuLy"].ToString();
                                diemGiamSat.DonViKhaiThac = Convert.ToInt32(dtr["DonViKhaiThac"].ToString());

                                int gioiHanLuuLuong = 1000;
                                int.TryParse(dtr["GioiHanLuuLuong"].ToString(), out gioiHanLuuLuong);
                                diemGiamSat.GioiHanLuuLuong = gioiHanLuuLuong;

                                diemGiamSats_GiaoThong.Add(diemGiamSat);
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

        public void LoadDiemGiamSat_AnNinh(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            try
            {
                diemGiamSats_GiaoThong.Clear();

                string commandString = "select * from tblDiemGiamSat order by ID";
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

                                DiemGiamSat diemGiamSat = new DiemGiamSat();
                                diemGiamSat.ID = Convert.ToInt32(dtr["ID"].ToString());
                                diemGiamSat.LoaiGiamSat = Convert.ToInt32(dtr["LoaiGiamSat"].ToString());
                                diemGiamSat.LoiGiamSat = dtr["LoiGiamSat"].ToString();
                                diemGiamSat.MaSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                                diemGiamSat.MoTaDiemGS = dtr["MoTaDiemGS"].ToString();
                                diemGiamSat.MaSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                                diemGiamSat.MoTaHuongGS = dtr["MoTaHuongGS"].ToString();
                                diemGiamSat.ThanhPhoTinh = dtr["ThanhPhoTinh"].ToString();
                                diemGiamSat.DonViQuanLy = dtr["DonViQuanLy"].ToString();
                                diemGiamSat.TenMayBatViPham = dtr["TenMayBatViPham"].ToString();
                                diemGiamSat.KinhDo = dtr["KinhDo"].ToString();
                                diemGiamSat.ViDo = dtr["ViDo"].ToString();
                                diemGiamSat.IPMayVMS = dtr["IPMayVMS"].ToString();

                                //if (dtr["AnhBanDo"] != DBNull.Value)
                                //{
                                //    diemGiamSat.AnhBanDo = SilverSea.AccessControl.ByteUntils.GetImage((byte[])dtr["AnhBanDo"]);
                                //}
                                //else
                                //    diemGiamSat.AnhBanDo = Image.FromFile("map.png");

                                diemGiamSat.GhiChu = dtr["GhiChu"].ToString();
                                diemGiamSat.IPDiemGiamSat = dtr["IPDiemGiamSat"].ToString();
                                diemGiamSat.ThuMucLuuAnh = dtr["ThuMucLuuAnh"].ToString();
                                diemGiamSat.ToaDoGPS = dtr["ToaDoGPS"].ToString();
                                diemGiamSat.CoChuGPS = Convert.ToInt32(dtr["CoChuGPS"].ToString());
                                diemGiamSat.IPMayXuLy = dtr["IPMayXuLy"].ToString();
                                diemGiamSat.DonViKhaiThac = Convert.ToInt32(dtr["DonViKhaiThac"].ToString());

                                int gioiHanLuuLuong = 1000;
                                int.TryParse(dtr["GioiHanLuuLuong"].ToString(), out gioiHanLuuLuong);
                                diemGiamSat.GioiHanLuuLuong = gioiHanLuuLuong;

                                diemGiamSats_GiaoThong.Add(diemGiamSat);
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

        #region nhom user load từ DB_AnNinh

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
                    dataGridView.Rows.Add(i.ToString(), "TẤT CẢ", "");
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
                    ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
                        ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                        return true;
                    }

                }
            }
            return false;
        }

        #endregion

        #region user load từ DB_AnNinh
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
            if (ExecuteCommand("insert into tblUser(ID, Name, Logins, Passwords, IDNhomUser, Description, QuanLyNguoiDung, CauHinhHeThong, BaoCaoLog, BaoCaoThongKe, BaoCaoWeb, QuanLyNhanVien, BCSuKien, BCAnhThumbnail, BCDoiChieu) values (" + nextUserID + ", N'" + user.Name + "', N'" + CryptorEngine.Encrypt(user.Login, true) + "', N'" + CryptorEngine.Encrypt(user.Password, true) + "', " + user.IdNhomUser + ", N'" + user.Description + "', '" + user.QuanLyNguoiDung + "', '" + user.CauHinhHeThong + "', '" + user.BaoCaoLog + "', '" + user.BaoCaoThongKe + "', '" + user.BaoCaoWeb + "', N'" + user.QuanLyNhanVien + "', N'" + user.BCSuKien + "', N'" + user.BCAnhThumbnail + "', N'" + user.BCDoiChieu + "')"))
            {
                user.ID = nextUserID;
                users.Add(user);
                nextUserID++;

                string mota = "Thêm tài khoản mới " + user.Name;
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                return true;
            }

            return false;
        }

        // Edit User
        public bool EditUser(User user, User userNew)
        {
            if (ExecuteCommand("update tblUser set Name = N'" + userNew.Name + "', Logins = N'" + CryptorEngine.Encrypt(userNew.Login, true) + "', Passwords = N'" + CryptorEngine.Encrypt(userNew.Password, true) + "', IDNhomUser = " + userNew.IdNhomUser + ", Description = N'" + userNew.Description + "', QuanLyNguoiDung = '" + user.QuanLyNguoiDung + "', CauHinhHeThong = '" + user.CauHinhHeThong + "', BaoCaoLog = '" + user.BaoCaoLog + "', BaoCaoThongKe = '" + user.BaoCaoThongKe + "', BaoCaoWeb = '" + user.BaoCaoWeb + "', QuanLyNhanVien = N'" + user.QuanLyNhanVien + "', BCSuKien = N'" + user.BCSuKien + "', BCAnhThumbnail = N'" + user.BCAnhThumbnail + "', BCDoiChieu = N'" + user.BCDoiChieu + "' where ID = " + user.ID + ""))
            {
                user = userNew;
                string mota = "Sửa tài khoản " + user.Name;
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                return true;
            }

            return false;
        }

        // Delete User
        public bool DeleteUser(User user)
        {
            if (user == currentUser)
            {
                SilverSeaMessageBox.Show("Không thể xóa Người sử dụng đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (SilverSeaMessageBox.Show("Bạn có thực sự muốn xóa Người sử dụng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (ExecuteCommand("delete from tblUser where ID = " + user.ID + ""))
                    {
                        users.Remove(user);
                        string mota = "Xóa tài khoản mới " + user.Name;
                        ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
                DataTable dt = databaseConnection.GetTable("select * from tblNhanVien order by ID");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        NhanVien nhanVien = new NhanVien();
                        nhanVien.ID = Convert.ToInt32(dtr["ID"].ToString());
                        nhanVien.HoTen = dtr["HoTen"].ToString();
                        nhanVien.BienSo = dtr["BienSo"].ToString();
                        nhanVien.DienThoai = dtr["DienThoai"].ToString();
                        nhanVien.DiaChi = dtr["DiaChi"].ToString();
                        nhanVien.MaSoNhanVien = dtr["MaSoNhanVien"].ToString();
                        nhanVien.PhongBan = dtr["PhongBan"].ToString();
                        nhanVien.ChucVu = dtr["ChucVu"].ToString();
                        nhanVien.Nhom = dtr["Nhom"].ToString();

                        nhanVien.GhiChu = dtr["GhiChu"].ToString();
                        nhanVien.IsKhoaNhanVien = Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString());
                        nhanVien.GioiTinh = Convert.ToInt16(dtr["GioiTinh"].ToString());
                        nhanVien.ADAcount = dtr["ADAcount"].ToString();
                        string thongTinKhuonMat = dtr["ThongTinKhuonMat"].ToString();
                        #region thông tin khuôn mặt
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
                        #endregion 
                        nhanVien.IsGioiHanMoCua = Convert.ToBoolean(dtr["IsGioiHanMoCua"].ToString());
                        nhanVien.ListIndexCameraMoCua = dtr["ListIndexCameraMoCua"].ToString();
                        nhanVien.IDLichMoCua = Convert.ToInt32(dtr["IDLichMoCua"].ToString());
                        nhanVien.NguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["NguongChonTrackbarDoiChieu"].ToString());
                        if (nhanVien.NguongChonTrackbarDoiChieu == 0)
                            nhanVien.NguongChonTrackbarDoiChieu = 1;
                        if (nhanVien.NguongChonTrackbarDoiChieu > 99)
                            nhanVien.NguongChonTrackbarDoiChieu = 99;

                        nhanVien.SoLanNhanDangLapLai = Convert.ToInt32(dtr["SoLanNhanDangLapLai"].ToString());

                        nhanVien.NamSinh = dtr["NamSinh"].ToString();
                        nhanVien.BietDanh = dtr["BietDanh"].ToString();
                        nhanVien.VuViec = dtr["VuViec"].ToString();
                        nhanVien.DonViCanCanhBao = dtr["DonViCanCanhBao"].ToString();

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
                string thongTinKhuonMat = JsonConvert.SerializeObject(nhanVien.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented);

                string commandString = "insert into tblNhanVien(HoTen, BienSo, DienThoai, DiaChi, MaSoNhanVien, PhongBan, ChucVu, GhiChu, FileAnhKhuonMatChinh, ThongTinKhuonMat, IsKhoaNhanVien, GioiTinh, ADAcount, IsGioiHanMoCua, ListIndexCameraMoCua, IDLichMoCua, NguongChonTrackbarDoiChieu, SoLanNhanDangLapLai, NamSinh, BietDanh, VuViec, DonViCanCanhBao, Nhom) values (N'" + nhanVien.HoTen + "', N'" + nhanVien.BienSo + "', '" + nhanVien.DienThoai + "', N'" + nhanVien.DiaChi + "', N'" + nhanVien.MaSoNhanVien + "', N'" + nhanVien.PhongBan + "', N'" + nhanVien.ChucVu + "', N'" + nhanVien.GhiChu + "', N'" + nhanVien.FileAnhKhuonMatChinh + "', N'" + thongTinKhuonMat + "', '" + nhanVien.IsKhoaNhanVien + "', " + nhanVien.GioiTinh + ", N'" + nhanVien.ADAcount + "', '" + nhanVien.IsGioiHanMoCua + "', N'" + nhanVien.ListIndexCameraMoCua + "', " + nhanVien.IDLichMoCua + ", " + nhanVien.NguongChonTrackbarDoiChieu + ", " + nhanVien.SoLanNhanDangLapLai + ", N'" + nhanVien.NamSinh + "', N'" + nhanVien.BietDanh + "', N'" + nhanVien.VuViec + "', N'" + nhanVien.DonViCanCanhBao + "', N'" + nhanVien.Nhom + "')";

                Int64 idTable = -1;
                if (ExecuteCommand(commandString + ";SELECT SCOPE_IDENTITY()", ref idTable))
                {
                    nhanVien.ID = (Int32)idTable;
                    nhanViens.Add(nhanVien);


                    string mota = "Thêm mới thông tin nhân viên, họ tên " + nhanVien.HoTen + ", điện thoại: " + nhanVien.DienThoai + ", phòng ban: " + nhanVien.PhongBan;
                    MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
                if (ExecuteCommand("update tblNhanVien set Nhom = N'" + nhanVien_Moi.Nhom + "' where ID = " + nhanVien_Moi.ID + ""))
                {
                    //Log
                    string mota = "Sửa thông tin nhóm, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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

                if (ExecuteCommand("update tblNhanVien set HoTen = N'" + nhanVien_Moi.HoTen + "', BienSo = N'" + nhanVien_Moi.BienSo + "', DienThoai = N'" + nhanVien_Moi.DienThoai + "', DiaChi = N'" + nhanVien_Moi.DiaChi + "', MaSoNhanVien=N'" + nhanVien_Moi.MaSoNhanVien + "', PhongBan=N'" + nhanVien_Moi.PhongBan + "', ChucVu=N'" + nhanVien_Moi.ChucVu + "', GhiChu=N'" + nhanVien_Moi.GhiChu + "', FileAnhKhuonMatChinh = N'" + nhanVien_Moi.FileAnhKhuonMatChinh + "', ThongTinKhuonMat=N'" + thongTinKhuonMat + "', IsKhoaNhanVien = '" + nhanVien_Moi.IsKhoaNhanVien + "', GioiTinh = " + nhanVien_Moi.GioiTinh + ", ADAcount = N'" + nhanVien_Moi.ADAcount + "', IsGioiHanMoCua = '" + nhanVien_Moi.IsGioiHanMoCua + "', ListIndexCameraMoCua = N'" + nhanVien_Moi.ListIndexCameraMoCua + "', IDLichMoCua = " + nhanVien_Moi.IDLichMoCua + ", NguongChonTrackbarDoiChieu = " + nhanVien_Moi.NguongChonTrackbarDoiChieu + ", SoLanNhanDangLapLai = " + nhanVien_Moi.SoLanNhanDangLapLai + ", NamSinh = N'" + nhanVien_Moi.NamSinh + "', BietDanh = N'" + nhanVien_Moi.BietDanh + "', VuViec = N'" + nhanVien_Moi.VuViec + "', DonViCanCanhBao = N'" + nhanVien_Moi.DonViCanCanhBao + "', Nhom = N'" + nhanVien_Moi.Nhom + "' where ID = " + nhanVien_Moi.ID + ""))
                {
                    //Log
                    string mota = "Sửa thông tin nhân viên, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
            if (ExecuteCommand("delete from tblNhanVien where ID = " + nhanVien.ID + ""))
            {

                nhanViens.Remove(nhanVien);

                string mota = "Xoá thông tin nhân viên, họ tên " + nhanVien.HoTen;
                MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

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
                                strings.Add(dtr["Name"].ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex);
                            logger.Error(ex.ToString());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table tblDiemGS: " + ex.Message);
            }
            return strings;
        }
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
                                diemGiamSat.MaSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                                diemGiamSat.TenDiemGS = dtr["TenDiemGS"].ToString();
                                diemGiamSat.MoTaDiemGS = dtr["MoTaDiemGS"].ToString();
                                diemGiamSat.MaSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                                diemGiamSat.MoTaHuongGS = dtr["MoTaHuongGS"].ToString();
                                diemGiamSat.DonViQuanLy = dtr["DonViQuanLy"].ToString();
                                diemGiamSat.GhiChu = dtr["GhiChu"].ToString();
                                diemGiamSat.TenTinhThanh = dtr["TenTinhThanh"].ToString();
                                diemGiamSat.TenQuanHuyen = dtr["TenQuanHuyen"].ToString();
                                diemGiamSat.TenPhuongXa = dtr["TenPhuongXa"].ToString();
                                diemGiamSat.TenTuyenDuong = dtr["TenTuyenDuong"].ToString();

                                diemGiamSat.DiaChiGPSGoogle = dtr["DiaChiGPSGoogle"].ToString();
                                diemGiamSat.ToaDoGPS = dtr["ToaDoGPS"].ToString();
                                diemGiamSat.KinhDo = Convert.ToDouble(dtr["KinhDo"].ToString());
                                diemGiamSat.ViDo = Convert.ToDouble(dtr["ViDo"].ToString());

                                if (dtr["AnhBanDo"] != DBNull.Value)
                                {
                                    diemGiamSat.AnhBanDo = byteArrayToImage((byte[])dtr["AnhBanDo"]);
                                }
                                else
                                    diemGiamSat.AnhBanDo = null;

                                diemGiamSat.CoChuGPS = Convert.ToInt32(dtr["CoChuGPS"].ToString());

                                diemGiamSat.DonViKhaiThac = dtr["DonViKhaiThac"].ToString();
                                diemGiamSat.IPDiemGiamSat = dtr["IPDiemGiamSat"].ToString();
                                diemGiamSat.IPMayVMS = dtr["IPMayVMS"].ToString();
                                diemGiamSat.IPMayXuLy = dtr["IPMayXuLy"].ToString();
                                diemGiamSat.ThuMucLuuAnh = dtr["ThuMucLuuAnh"].ToString();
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
                int coChuGPS = diemGiamSat.MaSoDiemGS;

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
                MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");



                string commandString = "insert into tblDiemGS (MaSoDiemGS, TenDiemGS, MoTaDiemGS, MaSoHuongGS, MoTaHuongGS," +
                        " DonViQuanLy, GhiChu,TenTinhThanh,TenQuanHuyen,TenPhuongXa,TenTuyenDuong," +
                        " AnhBanDo,CoChuGPS,DiaChiGPSGoogle,ToaDoGPS,KinhDo,ViDo,DonViKhaiThac," +
                        " IPDiemGiamSat,IPMayVMS,IPMayXuLy,ThuMucLuuAnh,TrangThaiSuDung) values ("
                        + maSoDiemGS + ", N'" + tenDiemGS + "', N'" + moTaDiemGS + "'," + maSoHuongGS + ", N'" + moTaHuongGS + "', N'"
                        + donViQuanLy + "', N'" + ghiChu + "', N'" + tenTinhThanh + "',N'" + tenQuanHuyen + "', N'" + tenPhuongXa + "', N'" + tenTuyenDuong
                        + "',@pAnhBanDoByte," + coChuGPS + ",N'" + diaChiGPSGoogle + "', N'" + toaDoGPS + "', N'" + kinhDo + "', N'" + viDo + "', N'" + donViKhaiThac
                        + "',N'" + ipDiemGiamSat + "', N'" + ipMayVMS + "', N'" + ipMayXuLy + "',  N'" + thuMucLuuAnh + "', " + trangThaiSuDung + ")";

                if (ExecuteCommand(commandString, "pAnhBanDoByte", anhBanDo))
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
            try
            {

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
                int coChuGPS = diemGiamSatNew.MaSoDiemGS;

                string diaChiGPSGoogle = diemGiamSatNew.DiaChiGPSGoogle;
                string toaDoGPS = diemGiamSatNew.ToaDoGPS;
                string kinhDo = diemGiamSatNew.KinhDo.ToString();
                string viDo = diemGiamSatNew.ViDo.ToString();


                string donViKhaiThac = diemGiamSatNew.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSatNew.IPDiemGiamSat;
                string ipMayVMS = diemGiamSatNew.IPMayVMS;
                string ipMayXuLy = diemGiamSatNew.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSatNew.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSatNew.TrangThaiSuDung;

                string commandString = "update tblDiemGS set " +
                    "MaSoDiemGS = " + maSoDiemGS + "," +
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
                    ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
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
                string mota = "xóa điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() + "--" + diemGiamSat.TenDiemGS;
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

        #endregion


        #region Lịch mở cửa

        public void LoadLichMoCuas()
        {
            lichMoCuas.Clear();

            try
            {
                DataTable dt = databaseConnection.GetTable("select * from tblLichMoCua order by ID");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        LichMoCua lichMoCua = new LichMoCua();
                        lichMoCua.ID = Convert.ToInt32(dtr["ID"].ToString());
                        lichMoCua.TenLich = dtr["TenLich"].ToString();
                        lichMoCua.NgayGio = Convert.ToDateTime(dtr["NgayGio"].ToString());
                        lichMoCua.NguoiLapLich = dtr["NguoiLapLich"].ToString();
                        lichMoCua.IsActive = Convert.ToBoolean(dtr["IsActive"].ToString());
                        lichMoCua.GhiChu = dtr["GhiChu"].ToString();

                        #region lịch thứ 2
                        string thu2SQL = dtr["Thu2"].ToString();
                        if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu2 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                        }
                        #endregion
                        #region lịch thứ 3
                        string thu3SQL = dtr["Thu3"].ToString();
                        if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu3 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                        }
                        #endregion
                        #region lịch thứ 4
                        string thu4SQL = dtr["Thu4"].ToString();
                        if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu4 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                        }
                        #endregion
                        #region lịch thứ 5
                        string thu5SQL = dtr["Thu5"].ToString();
                        if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu5 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                        }
                        #endregion
                        #region lịch thứ 6
                        string thu6SQL = dtr["Thu6"].ToString();
                        if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu6 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                        }
                        #endregion
                        #region lịch thứ 7
                        string thu7SQL = dtr["Thu7"].ToString();
                        if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu7 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                        }
                        #endregion
                        #region lịch chủ nhật
                        string chuNhatSQL = dtr["ChuNhat"].ToString();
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
                            //string thu2SQL = dtr["Thu2"].ToString();
                            if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                            {
                                listLichThu2 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                            }
                            #endregion
                            #region lịch thứ 3
                            //string thu3SQL = dtr["Thu3"].ToString();
                            if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                            {
                                listLichThu3 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                            }
                            #endregion
                            #region lịch thứ 4
                            //string thu4SQL = dtr["Thu4"].ToString();
                            if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                            {
                                listLichThu4 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                            }
                            #endregion
                            #region lịch thứ 5
                            //string thu5SQL = dtr["Thu5"].ToString();
                            if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                            {
                                listLichThu5 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                            }
                            #endregion
                            #region lịch thứ 6
                            //string thu6SQL = dtr["Thu6"].ToString();
                            if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                            {
                                listLichThu6 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                            }
                            #endregion
                            #region lịch thứ 7
                            //string thu7SQL = dtr["Thu7"].ToString();
                            if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                            {
                                listLichThu7 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                            }
                            #endregion
                            #region lịch chủ nhật
                            //string chuNhatSQL = dtr["ChuNhat"].ToString();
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

                                vehicle.VehicleType = dtr["VehicleType"].ToString();
                                vehicle.VehicleColor = dtr["VehicleColor"].ToString();
                                vehicle.VehicleBrand = dtr["VehicleBrand"].ToString();
                                vehicle.VehicleModel = dtr["VehicleModel"].ToString();
                                vehicle.VehicleGroup = dtr["VehicleGroup"].ToString();
                                vehicle.VehicleDetailInfo = dtr["VehicleDetailInfo"].ToString();

                                vehicle.OwnerCode = dtr["OwnerCode"].ToString();
                                vehicle.OwnerName = dtr["OwnerName"].ToString();


                                vehicle.OwnerBirthday = new DateTime(1970, 1, 1);
                                if (!string.IsNullOrEmpty(dtr["OwnerBirthday"].ToString()))
                                {
                                    vehicle.OwnerBirthday = Convert.ToDateTime(dtr["OwnerBirthday"].ToString());
                                }


                                if (dtr["OwnerSex"].ToString() != null && dtr["OwnerSex"].ToString() != "")
                                {
                                    vehicle.OwnerSex = Convert.ToInt16(dtr["OwnerSex"].ToString());
                                }
                                vehicle.OwnerPhone = dtr["OwnerPhone"].ToString();
                                vehicle.OwnerAddress = dtr["OwnerAddress"].ToString();
                                vehicle.OwnerGroup = dtr["OwnerGroup"].ToString();
                                vehicle.OwnerCompany = dtr["OwnerCompany"].ToString();
                                vehicle.OwnerDepartment = dtr["OwnerDepartment"].ToString();
                                vehicle.OwnerDetailInfo = dtr["OwnerDetailInfo"].ToString();
                                vehicle.Nhom = dtr["Nhom"].ToString();
                                vehicle.DatePhatLenhTruyTim = Convert.ToDateTime(dtr["NgayPhatLenhTruyTim"].ToString());
                                vehicle.DonViTruyTim = dtr["DonViTruyTim"].ToString();
                                vehicle.LyDoTruyTim = dtr["LyDoTruyTim"].ToString();
                                vehicle.DonViCanCanhBao = dtr["DonViCanCanhBao"].ToString();

                                if (dtr["BlackList"].ToString() != null && dtr["BlackList"].ToString() != "")
                                {
                                    vehicle.BlackList = Convert.ToInt16(dtr["BlackList"].ToString());
                                }
                                vehicle.BlackListGroupName = dtr["BlackListGroupName"].ToString();

                                if (dtr["WhiteList"].ToString() != null && dtr["WhiteList"].ToString() != "")
                                {
                                    vehicle.WhiteList = Convert.ToInt16(dtr["WhiteList"].ToString());
                                }
                                vehicle.WhiteListGroupName = dtr["WhiteListGroupName"].ToString();

                                if (dtr["Status"].ToString() != null && dtr["Status"].ToString() != "")
                                {
                                    vehicle.Status = Convert.ToInt16(dtr["Status"].ToString());
                                }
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
                string commandString = "INSERT INTO tblVehicle (PlateNumber, VehicleType, VehicleColor, VehicleBrand, VehicleModel, VehicleGroup, VehicleDetailInfo, " +
                                                                "OwnerCode, OwnerName,OwnerBirthday,OwnerSex, OwnerPhone, OwnerAddress, OwnerGroup, OwnerCompany, OwnerDepartment, OwnerDetailInfo, " +
                                                                "Nhom, NgayPhatLenhTruyTim, DonViTruyTim, LyDoTruyTim,DonViCanCanhBao, BlackList, BlackListGroupName, WhiteList, WhiteListGroupName, Status, Description) " +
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
                                                " N'" + nhom + "' , " +
                                                "  '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                                " N'" + donViTruyTim + "' ," +
                                                " N'" + lyDoTruyTim + "' ," +
                                                " N'" + donViCanCanhBao + "' ," +
                                                "   " + blackList + ", " +
                                                " N'" + blackListGroupName + "' ," +
                                                "   " + whiteList + ", " +
                                                " N'" + whiteListGroupName + "' ," +
                                                "   " + status + ", " +
                                                " N'" + description + "')";
                //Console.WriteLine(commandString);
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
                                string ownerCode, string ownerName, DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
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
                    currentVehicle.PlateNumber = plateNumber;

                    currentVehicle.VehicleType = vehicleType;
                    currentVehicle.VehicleColor = vehicleColor;
                    currentVehicle.VehicleBrand = vehicleBrand;
                    currentVehicle.VehicleModel = vehicleModel;
                    currentVehicle.VehicleGroup = vehicleGroup;
                    currentVehicle.VehicleDetailInfo = vehicleDetailInfo;

                    currentVehicle.OwnerCode = ownerCode;
                    currentVehicle.OwnerName = ownerName;
                    currentVehicle.OwnerBirthday = ownerBirthday;
                    currentVehicle.OwnerSex = ownerSex;
                    currentVehicle.OwnerPhone = ownerPhone;
                    currentVehicle.OwnerAddress = ownerAddress;
                    currentVehicle.OwnerGroup = ownerGroup;
                    currentVehicle.OwnerCompany = ownerCompany;
                    currentVehicle.OwnerDepartment = ownerDepartment;
                    currentVehicle.OwnerDetailInfo = ownerDetailInfo;

                    currentVehicle.Nhom = nhom;
                    currentVehicle.DatePhatLenhTruyTim = ngayPhatLenhTruyTim;
                    currentVehicle.DonViTruyTim = donViTruyTim;
                    currentVehicle.LyDoTruyTim = lyDoTruyTim;
                    currentVehicle.DonViCanCanhBao = donViCanCanhBao;

                    currentVehicle.BlackList = blackList;
                    currentVehicle.BlackListGroupName = blackListGroupName;
                    currentVehicle.WhiteList = whiteList;
                    currentVehicle.WhiteListGroupName = whiteListGroupName;

                    currentVehicle.Status = status;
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
                    logger.Information(path2);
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

        public void LoadAnh(string imgURL, PictureBox pic)
        {
            try
            {
                
                bool useLoaddAsync = false;
                if (imgURL.Length > 10)
                {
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
                MessageBox.Show(ex.ToString());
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

        public void DisplaySummary(DataGridView dataGridView, string commandString, string gioBatDau, string gioKetThuc)
        {
            try
            {
                dataGridView.SafeInvoke(d => d.DataSource = null);

                DataTable dt = GetTable(commandString);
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
                string command = "select * from tblDiemGiamSat order by id";
                DataTable dt = databaseConnection.GetTable(command);
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        listTen.Add(dt.Rows[i]["MoTaDiemGS"].ToString());
                    }
                }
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
