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
using Pg;
using SilverSea.Registration;
using STM_Monitor.Data.Repository;
using STM_Monitor.Core.Storage;
using STM_Monitor.Models.Settings;
using STM_Monitor.Core.Logging;
using STM_Monitor.Data.Connection;
using STM_Monitor.Core.Stores;

namespace STM_Monitor.Core
{
    public class Configuration
    {
        // setting.config của bản trước: chỉ đọc một lần để chuyển sang appsettings.json
        private string legacySettingFile = Application.StartupPath + @"\configFile\setting.config";
        public string dongboThoiGianFile = Application.StartupPath + @"\configFile\dongbothoigian.config";

        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;

        public bool isLogin = false;
        /// <summary>Mật khẩu mặc định của các bản trước, chỉ để nhận ra máy chưa đặt mật khẩu. Không dùng để đăng nhập.</summary>
        const string LegacyDefaultPassword = "12345";
        public string PassWord = "";
        public string MasterPassword = "";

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

        public Configuration()
        {

        }

        #region Database
        AppDatabase database;
        /// <summary>Kết nối CSDL chính, tạo ở lần dùng đầu từ connections.json.</summary>
        public AppDatabase Database
        {
            get { return database ?? (database = new AppDatabase(new Db(DatabaseEndpoint.ToPgOptions()))); }
        }

        DatabaseEndpoint databaseEndpoint;
        /// <summary>Máy chủ CSDL đang dùng.</summary>
        public DatabaseEndpoint DatabaseEndpoint
        {
            get
            {
                if (databaseEndpoint == null)
                {
                    string error;
                    AppConnections connections = ConnectionStore.Load(out error);
                    databaseEndpoint = connections != null && connections.Database != null ? connections.Database : new DatabaseEndpoint();
                }
                return databaseEndpoint;
            }
        }

        public Db db { get { return Database.Connection; } }
        MonitorRepository monitorRepo;

        public MonitorRepository Monitor
        {
            get
            {
                return monitorRepo ?? (monitorRepo = new MonitorRepository(db));
            }
        }

        #endregion

        #region app setting
        /// <summary>Đọc appsettings.json. Chưa có file: chuyển từ setting.config cũ nếu có, không thì tạo mặc định.</summary>
        public void LoadSetting()
        {
            if (!File.Exists(AppSettingsStore.FilePath))
            {
                ConvertLegacySettingFile();
                return;
            }
            try
            {
                Apply(AppSettingsStore.Load());
                ProtectMasterPassword();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được " + AppSettingsStore.FilePath + ": " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadSetting", ex);
            }
        }

        public void SaveSetting()
        {
            try
            {
                AppSettingsStore.Save(ToSettings());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không ghi được " + AppSettingsStore.FilePath + ": " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong SaveSetting", ex);
            }
        }

        /// <summary>Mật khẩu vạn năng vừa gõ tay vào file thì mã hóa rồi ghi lại.</summary>
        void ProtectMasterPassword()
        {
            if (MasterPassword == "" || MasterPassword.StartsWith(ConnectionStore.SecretPrefix, StringComparison.Ordinal)) return;
            MasterPassword = ConnectionStore.Protect(MasterPassword);
            SaveSetting();
        }

        /// <summary>Máy đã có mật khẩu riêng. false: máy mới cài hoặc còn để mật khẩu mặc định của bản cũ, phải đặt mật khẩu mới.</summary>
        public bool HasPassword
        {
            get { return !string.IsNullOrEmpty(PassWord) && PassWord != LegacyDefaultPassword && PassWord != CryptorEngine.Encrypt(LegacyDefaultPassword, true); }
        }

        /// <summary>Đúng mật khẩu đang đặt hoặc mật khẩu vạn năng. Chưa đặt mật khẩu thì chỉ mật khẩu vạn năng dùng được.</summary>
        public bool CheckPassword(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            if (input == ConnectionStore.Unprotect(MasterPassword)) return true;
            if (!HasPassword) return false;
            return CryptorEngine.Encrypt(input, true) == PassWord;
        }

        void ConvertLegacySettingFile()
        {
            bool legacy = File.Exists(legacySettingFile);
            if (legacy && !ReadLegacySettingFile()) return;
            SaveSetting();
            if (!legacy || !File.Exists(AppSettingsStore.FilePath)) return;
            try
            {
                File.Delete(legacySettingFile + ".bak");
                File.Move(legacySettingFile, legacySettingFile + ".bak");   // đổi tên để không ai sửa nhầm
                AppLog.Add(LogType.Info, LogModule.App, "Đã chuyển setting.config sang appsettings.json");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không đổi tên được setting.config", ex);
            }
        }

        static DateTime Today(TimeSpan time)
        {
            return DateTime.Today.Add(time);
        }

        static TimeSpan TimeOf(DateTime value)
        {
            return new TimeSpan(value.Hour, value.Minute, value.Second);
        }

        static void CopyDays(bool[] from, bool[] to)
        {
            if (from != null) Array.Copy(from, to, Math.Min(from.Length, to.Length));
        }

        void Apply(AppSettings s)
        {
            PassWord = s.Password ?? "";
            MasterPassword = s.MasterPassword ?? "";

            ScheduleSettings restart = s.Restart ?? new ScheduleSettings();
            isTuDongKhoiDongLaiMayTinh = restart.Enabled;
            CopyDays(restart.Days, ngayKhoiDongLai);
            gioKhoiDongLai = Today(restart.Time);

            ElasticBackupSettings backup = s.ElasticBackup ?? new ElasticBackupSettings();
            isTuDongBackUpES = backup.Enabled;
            CopyDays(backup.Days, ngayBackUpES);
            gioBackUpES = Today(backup.Time);
            inputES = backup.SourceFolder ?? "";
            outputES = backup.TargetFolder ?? "";
            soNgayLuuTruBackup = backup.KeepDays;

            SoftwareSettings pm1 = s.Software1 ?? new SoftwareSettings();
            tenPhanMem1 = pm1.Name ?? "";
            duongDanPM1 = pm1.Path ?? "";
            tenPhanMemLuuSQL1 = pm1.DatabaseName ?? "";
            isGiamSatPMKhiBiTreo1 = pm1.CloseWhenHung;
            isBatPMKhiKhongChay1 = pm1.StartWhenStopped;
            SoftwareSettings pm2 = s.Software2 ?? new SoftwareSettings();
            tenPhanMem2 = pm2.Name ?? "";
            duongDanPM2 = pm2.Path ?? "";
            tenPhanMemLuuSQL2 = pm2.DatabaseName ?? "";
            isGiamSatPMKhiBiTreo2 = pm2.CloseWhenHung;
            isBatPMKhiKhongChay2 = pm2.StartWhenStopped;
            SoftwareSettings pm3 = s.Software3 ?? new SoftwareSettings();
            tenPhanMem3 = pm3.Name ?? "";
            duongDanPM3 = pm3.Path ?? "";
            tenPhanMemLuuSQL3 = pm3.DatabaseName ?? "";
            isGiamSatPMKhiBiTreo3 = pm3.CloseWhenHung;
            isBatPMKhiKhongChay3 = pm3.StartWhenStopped;

            nguongGS = s.MonitorThreshold;
            soLanDemKhoiDongPhanMem = s.StartCountdown;
            isDongPMKhiNotResponding = s.CloseWhenNotResponding;
            isDongBoThoiGianCamera = s.SyncCameraTime;
            ResolutionSettings resolution = s.Resolution ?? new ResolutionSettings();
            isSetDoPhanGiai = resolution.Enabled;
            chieuRong = resolution.Width;
            chieuCao = resolution.Height;

            CleanupSettings video1 = s.VideoCleanup1 ?? new CleanupSettings();
            isTuDongXoaFolderVideo = video1.Enabled;
            tenFolderVideo = video1.Folder ?? "";
            CleanupSettings video2 = s.VideoCleanup2 ?? new CleanupSettings();
            isTuDongXoaFolderVideo2 = video2.Enabled;
            tenFolderVideo2 = video2.Folder ?? "";
            CleanupSettings image1 = s.ImageCleanup1 ?? new CleanupSettings();
            isTuDongXoaFolderAnh = image1.Enabled;
            tenFolderAnh = image1.Folder ?? "";
            dungLuongXoaTran = image1.FreeGb;
            CleanupSettings image2 = s.ImageCleanup2 ?? new CleanupSettings();
            isTuDongXoaFolderAnh2 = image2.Enabled;
            tenFolderAnh2 = image2.Folder ?? "";
            dungLuongXoaTran2 = image2.FreeGb;
            CleanupSettings image3 = s.ImageCleanup3 ?? new CleanupSettings();
            isTuDongXoaFolderAnh3 = image3.Enabled;
            tenFolderAnh3 = image3.Folder ?? "";
            dungLuongXoaTran3 = image3.FreeGb;
            isXoaTranIndexES = s.TrimElasticIndex;

            InfraredSettings infrared = s.Infrared ?? new InfraredSettings();
            enableIRControl = infrared.Enabled;
            timeStartIR = Today(infrared.Start);
            timeStopIR = Today(infrared.Stop);

            ComputerSettings computer = s.Computer ?? new ComputerSettings();
            masoMayTinh = computer.Code;
            IPMayTinh = computer.Ip ?? "";
            TenMayTinh = computer.Name ?? "";
            isGiamSatCPURam = computer.MonitorCpuRam;
            isGiamSatDiskSSD = computer.MonitorSsd;
            isGiamSatDiskData = computer.MonitorDataDisk;
            isGiamSatBangThongMang = computer.MonitorNetwork;
            tenCardMang = computer.NetworkCard ?? "";
        }

        AppSettings ToSettings()
        {
            return new AppSettings
            {
                Password = PassWord,
                MasterPassword = MasterPassword,
                Restart = new ScheduleSettings { Enabled = isTuDongKhoiDongLaiMayTinh, Days = ngayKhoiDongLai, Time = TimeOf(gioKhoiDongLai) },
                ElasticBackup = new ElasticBackupSettings
                {
                    Enabled = isTuDongBackUpES, Days = ngayBackUpES, Time = TimeOf(gioBackUpES),
                    SourceFolder = inputES, TargetFolder = outputES, KeepDays = soNgayLuuTruBackup,
                },
                Software1 = new SoftwareSettings
                {
                    Name = tenPhanMem1, Path = duongDanPM1, DatabaseName = tenPhanMemLuuSQL1,
                    CloseWhenHung = isGiamSatPMKhiBiTreo1, StartWhenStopped = isBatPMKhiKhongChay1,
                },
                Software2 = new SoftwareSettings
                {
                    Name = tenPhanMem2, Path = duongDanPM2, DatabaseName = tenPhanMemLuuSQL2,
                    CloseWhenHung = isGiamSatPMKhiBiTreo2, StartWhenStopped = isBatPMKhiKhongChay2,
                },
                Software3 = new SoftwareSettings
                {
                    Name = tenPhanMem3, Path = duongDanPM3, DatabaseName = tenPhanMemLuuSQL3,
                    CloseWhenHung = isGiamSatPMKhiBiTreo3, StartWhenStopped = isBatPMKhiKhongChay3,
                },
                MonitorThreshold = nguongGS,
                StartCountdown = soLanDemKhoiDongPhanMem,
                CloseWhenNotResponding = isDongPMKhiNotResponding,
                SyncCameraTime = isDongBoThoiGianCamera,
                Resolution = new ResolutionSettings { Enabled = isSetDoPhanGiai, Width = chieuRong, Height = chieuCao },
                VideoCleanup1 = new CleanupSettings { Enabled = isTuDongXoaFolderVideo, Folder = tenFolderVideo },
                VideoCleanup2 = new CleanupSettings { Enabled = isTuDongXoaFolderVideo2, Folder = tenFolderVideo2 },
                ImageCleanup1 = new CleanupSettings { Enabled = isTuDongXoaFolderAnh, Folder = tenFolderAnh, FreeGb = dungLuongXoaTran },
                ImageCleanup2 = new CleanupSettings { Enabled = isTuDongXoaFolderAnh2, Folder = tenFolderAnh2, FreeGb = dungLuongXoaTran2 },
                ImageCleanup3 = new CleanupSettings { Enabled = isTuDongXoaFolderAnh3, Folder = tenFolderAnh3, FreeGb = dungLuongXoaTran3 },
                TrimElasticIndex = isXoaTranIndexES,
                Infrared = new InfraredSettings { Enabled = enableIRControl, Start = TimeOf(timeStartIR), Stop = TimeOf(timeStopIR) },
                Computer = new ComputerSettings
                {
                    Code = masoMayTinh, Ip = IPMayTinh, Name = TenMayTinh,
                    MonitorCpuRam = isGiamSatCPURam, MonitorSsd = isGiamSatDiskSSD, MonitorDataDisk = isGiamSatDiskData,
                    MonitorNetwork = isGiamSatBangThongMang, NetworkCard = tenCardMang,
                },
            };
        }

        bool ReadLegacySettingFile()
        {
            FileStream fs = null;
            XmlTextReader xmlIn = null;

            try
            {
                // open file
                fs = new FileStream(legacySettingFile, FileMode.Open, FileAccess.Read);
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

                return true;
            }
            // catch any exceptions
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error while load setting file: " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi đọc setting.config", ex);
                return false;
            }
            finally
            {
                if (xmlIn != null)
                    xmlIn.Close();
            }
        }
        #endregion

    }
}
