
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
using STM_KhaiThac_AnNinh.Models.Settings;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Startup;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Cấu hình camera và file thiết lập của máy này (configFile/appsettings.json).</summary>
    public partial class Configuration
    {
        #region app setting
        // configFile\appsettings.json (xem Models/Settings/AppSettings.cs); file setting_BaoCao.config cũ được tự chuyển sang (LegacyConfigMigration).

        // đọc appsettings.json, chuyển file cấu hình cũ trước nếu còn. Không có file: null, error = null
        static AppSettings ReadAppSettingsFile(out string error)
        {
            LegacyConfigMigration.Run(configFolder, connectionsFile, appSettingsFile);
            return JsonConfigFile.Load<AppSettings>(appSettingsFile, out error);
        }

        /// <summary>
        /// Nạp các thiết lập cần lúc khởi động, trước khi tạo Configuration: thời gian đếm ngược, thư mục ảnh.
        /// Chưa có file hoặc lỗi thì giữ mặc định (lỗi sẽ được báo khi nạp đầy đủ ở LoadAppSettingFile).
        /// </summary>
        public static void LoadStartupSettings()
        {
            string error;
            AppSettings s = ReadAppSettingsFile(out error);
            if (s == null) return;
            StaticPool.language = s.Language == "en-US" ? "en-US" : "vi";
            timeDemNguoc = Math.Max(0, s.StartupDelaySeconds);
            imageFolder = s.ImageFolder ?? "";
        }

        /// <summary>
        /// Nạp thiết lập của máy này. Chưa có file thì tạo file mặc định; file lỗi thì báo và giữ nguyên file (không ghi đè)
        /// để còn sửa tay được.
        /// </summary>
        public void LoadAppSettingFile()
        {
            string error;
            AppSettings s = ReadAppSettingsFile(out error);
            if (s == null)
            {
                if (error != null)
                {
                    if (IsUiThread()) MessageBox.Show(Lang.T("Lỗi đọc file cấu hình: ") + error, Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "Chưa có file thiết lập, tạo file với giá trị mặc định.", data: new { appSettingsFile = appSettingsFile });
                    SaveAppSettingFile();
                }
                return;
            }

            ApplyAppSettings(s);
        }

        void ApplyAppSettings(AppSettings s)
        {
            SetLogLevel(s.LogLevel);
            timeDemNguoc = Math.Max(0, s.StartupDelaySeconds);
            imageFolder = s.ImageFolder ?? "";

            isLockMaxMinProgram = s.LockMaxMinProgram;
            isKhoiDongLaiPMLuc0Gio = s.RestartAtMidnight;
            timerNDKM = s.FaceRecognitionTimer > 0 ? s.FaceRecognitionTimer : 300;
            isNhanDangNhieuKM = s.MultiFaceRecognition;
            jsonLuaChonCamera = s.CameraSelection ?? new JsonLuaChonCamera();
            jsonLuaChonIODevice = s.IoDeviceSelection ?? new JsonLuaChonIODevice();

            isIO = s.UseIo;
            isSMS = s.UseSms;
            isEmail = s.UseEmail;

            CheDoXoaDuLieu = s.DataDeleteMode;
            soNgayTuDongXoaDuLieu = Math.Max(6, s.AutoDeleteDays);
            dungLuongXoaTran = s.DiskFullDeleteGb;
            thoiGianGiuMoCua = s.DoorHoldSeconds;

            FaceApiSettings api = s.FaceApi ?? new FaceApiSettings();
            apiFaceIP = api.Ip ?? "";
            apiFacePort = api.Port;
            apiFaceKey = api.Key ?? "";
            vlcLink = s.VlcPath ?? "";
            mapServerUrl = s.MapServerUrl ?? "";
            mapProvider = s.MapProvider ?? "";
            googleMapsApiKey = s.GoogleMapsApiKey ?? "";
            isMayNoiBoCATP = s.IsCatpInternalMachine;

            RememberLoginSettings remember = s.RememberLogin ?? new RememberLoginSettings();
            rememberLogin = remember.Enabled;
            login = remember.Login ?? "";
            password = LocalSecret.Unprotect(remember.PasswordProtected);
        }

        /// <summary>Bản chụp thiết lập hiện tại (để so sánh trước và sau khi sửa, ghi nhật ký).</summary>
        public AppSettings SnapshotSettings() { return ToAppSettings(); }

        AppSettings ToAppSettings()
        {
            return new AppSettings
            {
                LogLevel = logLevelSwitch.MinimumLevel.ToString(),
                Language = StaticPool.language,
                StartupDelaySeconds = timeDemNguoc,
                ImageFolder = imageFolder ?? "",
                LockMaxMinProgram = isLockMaxMinProgram,
                RestartAtMidnight = isKhoiDongLaiPMLuc0Gio,
                FaceRecognitionTimer = timerNDKM,
                MultiFaceRecognition = isNhanDangNhieuKM,
                CameraSelection = jsonLuaChonCamera,
                IoDeviceSelection = jsonLuaChonIODevice,
                UseIo = isIO,
                UseSms = isSMS,
                UseEmail = isEmail,
                DataDeleteMode = CheDoXoaDuLieu,
                AutoDeleteDays = soNgayTuDongXoaDuLieu,
                DiskFullDeleteGb = dungLuongXoaTran,
                DoorHoldSeconds = thoiGianGiuMoCua,
                FaceApi = new FaceApiSettings { Ip = apiFaceIP ?? "", Port = apiFacePort, Key = apiFaceKey ?? "" },
                VlcPath = vlcLink ?? "",
                MapServerUrl = mapServerUrl ?? "",
                MapProvider = mapProvider ?? "",
                GoogleMapsApiKey = googleMapsApiKey ?? "",
                IsCatpInternalMachine = isMayNoiBoCATP,
                RememberLogin = new RememberLoginSettings
                {
                    Enabled = rememberLogin,
                    Login = login ?? "",
                    PasswordProtected = rememberLogin ? LocalSecret.Protect(password) : "",
                },
            };
        }

        // save app setting file
        public void SaveAppSettingFile()
        {
            try
            {
                JsonConfigFile.Save(appSettingsFile, ToAppSettings());
            }
            catch (Exception ex)
            {
                MessageBox.Show(Lang.T("Không ghi được file cấu hình ") + appSettingsFile + ": " + ex.Message, Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong SaveAppSettingFile", ex);
            }
        }
        #endregion

    }
}
