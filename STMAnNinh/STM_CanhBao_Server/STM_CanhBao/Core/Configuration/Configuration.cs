using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Xml;
using System.Windows.Forms;
using System.Reflection;
using System.ComponentModel;
using System.Data;
using Serilog;
using SilverSea.Untilities;
using Pg;
using SilverSea.Registration;
using System.Web.UI.WebControls;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Integration.Mqtt;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Integration.Io;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Data.Connection;
using STM_CanhBao.Core.Stores;
using STM_CanhBao.Models.Settings;

namespace STM_CanhBao.Core
{
    public class Configuration
    {
        // setting.config của bản trước: chỉ đọc một lần để chuyển sang appsettings.json
        private string legacySettingFile = Application.StartupPath + @"\configFile\setting.config";

        // information about Login
        public bool rememberLogin = true;
        public string login = "";
        public string password = "";   // mật khẩu ghi nhớ: dạng rõ chỉ trong bộ nhớ, trong file được mã hóa DPAPI (LocalSecret)

        public bool isPhanMemServer = false;
        public bool isDaySuKienLenMQTT = false;
        public bool isKhoiDongLai = false;
        public string ipMQTTServer = "127.0.0.1";
        public int portMQTTServer = 1883;

        //bien dat thoi gian
        public int thoiGianCapNhatDuLieu = 3; //giay
        public int soBanGhiCapNhat = 20;
        public int baoCaoChayMacDinh = 0; //0 là không hiện báo cáo nào
        public string ipMayChu = "192.168.1.100";
        public int LengthCutString = 3;
        public int soThangCapNhatBienSo = 6;

        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        public int gioiHanSoLuotViPham = 1;
        public bool isLoiKetNoiMayChu = false;
        public string linkFolderDuLieuBienSo = "C:\\Database";
        public bool isTuDongLinkAnhToiMayXuLy = false;
        public int thoiGianChiaNhoTimKiem = 1;
        public int soBanGhiTrong1Trang = 6;
        public string diaPhuong = "";

        public bool isBaoCaoCapNhat = false;
        public bool isBaoCaoCapNhatTTP = false;

        AppDatabase database;
        /// <summary>Kết nối CSDL chính, tạo ở lần dùng đầu từ connections.json.</summary>
        public AppDatabase Database
        {
            get { return database ?? (database = new AppDatabase(new Db(LoadDatabaseEndpoint().ToPgOptions()))); }
        }

        static DatabaseEndpoint LoadDatabaseEndpoint()
        {
            string error;
            AppConnections connections = ConnectionStore.Load(out error);
            return connections != null && connections.Database != null ? connections.Database : new DatabaseEndpoint();
        }

        public Db db { get { return Database.Connection; } }
        // constructor
        public Configuration()
        {
            //// log4net config
            //BasicConfigurator.Configure();
            //XmlConfigurator.Configure();
        }

        #region Database
        Repositories repo;
        /// <summary>Các repository (tủ kỹ thuật, máy tính giám sát, cảnh báo, người dùng/vai trò) dùng chung kết nối chính.</summary>
        public Repositories Repo
        {
            get
            {
                return repo ?? (repo = new Repositories(db));
            }
        }

        #endregion

        #region app setting
        /// <summary>Đọc appsettings.json. Chưa có file: chuyển từ setting.config cũ nếu có, không thì tạo mặc định.</summary>
        public void LoadAppSettingFile()
        {
            if (!File.Exists(AppSettingsStore.FilePath))
            {
                ConvertLegacySettingFile();
                return;
            }
            try
            {
                Apply(AppSettingsStore.Load());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được file cấu hình phần mềm. Chi tiết xem trong nhật ký phần mềm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadAppSettingFile", ex);
            }
        }

        public void SaveAppSettingFile()
        {
            try
            {
                AppSettingsStore.Save(ToSettings());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không ghi được file cấu hình phần mềm. Chi tiết xem trong nhật ký phần mềm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong SaveAppSettingFile", ex);
            }
        }

        void ConvertLegacySettingFile()
        {
            bool legacy = File.Exists(legacySettingFile);
            if (legacy && !ReadLegacySettingFile()) return;
            SaveAppSettingFile();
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

        void Apply(AppSettings s)
        {
            RememberLoginSettings remember = s.RememberLogin ?? new RememberLoginSettings();
            MqttSettings mqtt = s.Mqtt ?? new MqttSettings();
            rememberLogin = remember.Enabled;
            login = remember.Login;
            password = LocalSecret.Unprotect(remember.PasswordProtected);
            thoiGianCapNhatDuLieu = s.RefreshSeconds;
            soBanGhiCapNhat = s.RefreshRecordCount;
            baoCaoChayMacDinh = s.DefaultReport;
            gioiHanSoLuotViPham = s.ViolationLimit;
            linkFolderDuLieuBienSo = s.PlateDataFolder;
            isTuDongLinkAnhToiMayXuLy = s.AutoLinkImageToProcessingMachine;
            thoiGianChiaNhoTimKiem = s.SearchSplitTime == 0 ? 1 : s.SearchSplitTime;
            soBanGhiTrong1Trang = Math.Max(6, s.RecordsPerPage);
            diaPhuong = s.Locality;
            isPhanMemServer = s.ServerMode;
            isKhoiDongLai = s.AutoRestart;
            isDaySuKienLenMQTT = s.PublishEventsToMqtt;
            ipMQTTServer = mqtt.Host;
            portMQTTServer = mqtt.Port;
        }

        AppSettings ToSettings()
        {
            return new AppSettings
            {
                RefreshSeconds = thoiGianCapNhatDuLieu,
                RefreshRecordCount = soBanGhiCapNhat,
                DefaultReport = baoCaoChayMacDinh,
                ViolationLimit = gioiHanSoLuotViPham,
                PlateDataFolder = linkFolderDuLieuBienSo,
                AutoLinkImageToProcessingMachine = isTuDongLinkAnhToiMayXuLy,
                SearchSplitTime = thoiGianChiaNhoTimKiem,
                RecordsPerPage = soBanGhiTrong1Trang,
                Locality = diaPhuong,
                ServerMode = isPhanMemServer,
                AutoRestart = isKhoiDongLai,
                PublishEventsToMqtt = isDaySuKienLenMQTT,
                Mqtt = new MqttSettings { Host = ipMQTTServer, Port = portMQTTServer },
                RememberLogin = new RememberLoginSettings
                {
                    Enabled = rememberLogin,
                    Login = login,
                    PasswordProtected = rememberLogin ? LocalSecret.Protect(password) : "",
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

                // check for main node
                if (xmlIn.Name != "configuration")
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Can not find configuration node");
                    throw new ApplicationException("");
                }

                // move to next node
                xmlIn.Read();
                if (xmlIn.NodeType == XmlNodeType.EndElement)
                    xmlIn.Read();

                // check for remember login node
                if (xmlIn.Name != "RememberLogin")
                    throw new ApplicationException("");

                // read setting
                rememberLogin = Convert.ToBoolean(xmlIn.GetAttribute("rememberLogin"));
                login = xmlIn.GetAttribute("login");
                password = LocalSecret.Unprotect(xmlIn.GetAttribute("passwordProtected"));

                // move to next node
                xmlIn.Read();
                if (xmlIn.NodeType == XmlNodeType.EndElement)
                    xmlIn.Read();

                // check for remember login node
                if (xmlIn.Name != "Option")
                    throw new ApplicationException("");

                // read setting
                thoiGianCapNhatDuLieu = Convert.ToInt16(xmlIn.GetAttribute("thoiGianCapNhatDuLieu"));
                soBanGhiCapNhat = Convert.ToInt16(xmlIn.GetAttribute("soBanGhiCapNhat"));
                baoCaoChayMacDinh = Convert.ToInt16(xmlIn.GetAttribute("baoCaoChayMacDinh"));
                gioiHanSoLuotViPham = Convert.ToInt16(xmlIn.GetAttribute("gioiHanSoLuotViPham"));
                linkFolderDuLieuBienSo = xmlIn.GetAttribute("linkFolderDuLieuBienSo");
                isTuDongLinkAnhToiMayXuLy = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongLinkAnhToiMayXuLy"));
                thoiGianChiaNhoTimKiem = Convert.ToInt16(xmlIn.GetAttribute("thoiGianChiaNhoTimKiem"));
                if (thoiGianChiaNhoTimKiem == 0)
                    thoiGianChiaNhoTimKiem = 1;
                soBanGhiTrong1Trang = Convert.ToInt16(xmlIn.GetAttribute("soBanGhiTrong1Trang"));
                if (soBanGhiTrong1Trang < 6)
                    soBanGhiTrong1Trang = 6;
                diaPhuong = xmlIn.GetAttribute("DiaPhuong");
                isPhanMemServer = Convert.ToBoolean(xmlIn.GetAttribute("isPhanMemServer"));
                isDaySuKienLenMQTT = Convert.ToBoolean(xmlIn.GetAttribute("isDaySuKienLenMQTT"));
                isKhoiDongLai = Convert.ToBoolean(xmlIn.GetAttribute("isKhoiDongLai"));
                ipMQTTServer = xmlIn.GetAttribute("ipMQTTServer");
                portMQTTServer = Convert.ToInt32(xmlIn.GetAttribute("portMQTTServer"));
                // move to next node
                xmlIn.Read();
                if (xmlIn.NodeType == XmlNodeType.EndElement)
                    xmlIn.Read();

                return true;
            }
            // catch any exceptions
            catch (Exception ex)
            {
                MessageBox.Show("Error while reading config file: " + ex.ToString());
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
