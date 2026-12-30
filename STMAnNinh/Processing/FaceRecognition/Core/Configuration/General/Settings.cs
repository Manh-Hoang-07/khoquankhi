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
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region app setting
        // Äá»c appsettings.json (RememberLogin + báº£n dá»± phÃ²ng) rá»“i Ä‘á»c cáº¥u hÃ¬nh cá»§a mÃ¡y xá»­ lÃ½ tá»« CSDL (Æ°u tiÃªn CSDL).
        public void LoadAppSettingFile()
        {
            DocFileCauHinh();
            NapCauHinhMay();
        }

        void DocFileCauHinh()
        {
            // luÃ´n báº­t, khÃ´ng cáº¥u hÃ¬nh Ä‘Æ°á»£c
            isLockMaxMinProgram = true;
            isKhoiDongLaiPMLuc0Gio = true;

            try
            {
                AppSettings s = AppSettingsFile.Load(appSettingsFile);
                if (s != null)
                    ApplyAppSettings(s);
                else
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "KhÃ´ng cÃ³ file cÃ i Ä‘áº·t, táº¡o má»›i (cáº¥u hÃ¬nh mÃ¡y láº¥y tá»« CSDL)", data: new { file = appSettingsFile });
                    GhiFileCauHinh();
                }
            }
            catch (Exception ex)
            {
                // giá»¯ nguyÃªn file Ä‘á»ƒ cÃ²n sá»­a tay Ä‘Æ°á»£c; cáº¥u hÃ¬nh mÃ¡y láº¥y tá»« CSDL
                AppLog.Add(LogType.Error, LogModule.App, "Äá»c file cÃ i Ä‘áº·t lá»—i", ex, new { file = appSettingsFile });
            }
        }

        void ApplyAppSettings(AppSettings s)
        {
            duongDanVlc = s.VlcPath ?? "";
            aiMaxRequestsPerServer = s.AiMaxRequestsPerServer > 0 ? s.AiMaxRequestsPerServer : STM_AnNinh.Integration.Api.AiHttp.DefaultMaxRequestsPerServer;
            if (!STM_AnNinh.Integration.Api.AiHttp.ConfigureMaxRequests(aiMaxRequestsPerServer))
                AppLog.Add(LogType.Warning, LogModule.App, "Thay Ä‘á»•i giá»›i háº¡n HTTP AI cÃ³ hiá»‡u lá»±c sau khi khá»Ÿi Ä‘á»™ng láº¡i");
            timerNDKM = s.FaceRecognitionTimer > 0 ? s.FaceRecognitionTimer : 500;
            isNhanDangNhieuKM = s.MultiFaceRecognition;
            hienThiPopup = s.ShowPopup;
            phatAmThanh = s.PlaySound;
            isCanhBaoFormat = s.FormattedAlert;
            CheDoXoaDuLieu = s.DataDeleteMode;
            soNgayTuDongXoaDuLieu = Math.Max(6, s.AutoDeleteDays);
            dungLuongXoaTran = s.DiskFullDeleteGb;
            thoiGianGiuMoCua = s.DoorHoldSeconds;
            soKMXuLyHienThi = s.ProcessedFacesShown;
            soKMCanhBaoHienThi = s.AlertFacesShown;
            congServiceKhauTrang = s.MaskServicePort;
            ipMayTinh = s.ComputerIp ?? "";
            isSuDungTimerChinhXac = s.UsePreciseTimer;

            ApiEndpointSettings api = s.FaceApi ?? new ApiEndpointSettings(88);
            apiFaceIP = api.Ip ?? ""; apiFacePort = api.Port; apiFaceKey = api.Key ?? ""; apiFacePath = api.Path ?? "";
            api = s.FaceEmotionApi ?? new ApiEndpointSettings(89);
            apiFaceEmotionIP = api.Ip ?? ""; apiFaceEmotionPort = api.Port; apiFaceEmotionKey = api.Key ?? ""; apiFaceEmotionPath = api.Path ?? "";
            api = s.HeadApi ?? new ApiEndpointSettings(88);
            apiHeadIP = api.Ip ?? ""; apiHeadPort = api.Port; apiHeadKey = api.Key ?? ""; apiHeadPath = api.Path ?? "";
            api = s.WeaponApi ?? new ApiEndpointSettings(88);
            apiVuKhiIP = api.Ip ?? ""; apiVuKhiPort = api.Port; apiVuKhiKey = api.Key ?? ""; apiVuKhiPath = api.Path ?? "";
            api = s.SigLIPApi ?? new ApiEndpointSettings(8010);
            apiSigLIPIP = api.Ip ?? ""; apiSigLIPPort = api.Port; apiSigLIPKey = api.Key ?? "";
            siglipTimeoutMs = s.SigLIPTimeoutMs > 0 ? s.SigLIPTimeoutMs : 2000;
            api = s.FightApi ?? new ApiEndpointSettings(89);
            apiDanhNhauIP = api.Ip ?? ""; apiDanhNhauPort = api.Port; apiDanhNhauKey = api.Key ?? ""; apiDanhNhauPath = api.Path ?? "";
            api = s.PoseApi ?? new ApiEndpointSettings(89);
            apiPoseIP = api.Ip ?? ""; apiPosePort = api.Port; apiPoseKey = api.Key ?? ""; apiPosePath = api.Path ?? "";
            api = s.PlateApi ?? new ApiEndpointSettings(88);
            apiBienSoIP = api.Ip ?? ""; apiBienSoPort = api.Port; apiBienSoKey = api.Key ?? ""; apiBienSoPath = api.Path ?? "";

            RememberLoginSettings remember = s.RememberLogin ?? new RememberLoginSettings();
            rememberLogin = remember.Enabled;
            login = remember.Login ?? "";
            password = LocalSecret.Unprotect(remember.PasswordProtected);

            PanelLayoutSettings layout = s.Layout ?? new PanelLayoutSettings();
            rongPanelCamera = layout.CameraPanel;
            caoPanelDoiTuong = layout.ObjectPanel;
            rongPanelKhuonMat = layout.FacePanel;
            rongPanelBienSo = layout.PlatePanel;
        }

        static ApiEndpointSettings Endpoint(string ip, int port, string key, string path)
        {
            return new ApiEndpointSettings { Ip = ip ?? "", Port = port, Key = key ?? "", Path = path ?? "" };
        }

        /// <summary>Báº£n chá»¥p thiáº¿t láº­p hiá»‡n táº¡i (Ä‘á»ƒ so sÃ¡nh trÆ°á»›c vÃ  sau khi sá»­a, ghi nháº­t kÃ½).</summary>
        public AppSettings SnapshotSettings() { return ToAppSettings(); }

        AppSettings ToAppSettings()
        {
            return new AppSettings
            {
                AiMaxRequestsPerServer = aiMaxRequestsPerServer,
                FaceRecognitionTimer = timerNDKM,
                MultiFaceRecognition = isNhanDangNhieuKM,
                ShowPopup = hienThiPopup,
                PlaySound = phatAmThanh,
                FormattedAlert = isCanhBaoFormat,
                DataDeleteMode = CheDoXoaDuLieu,
                AutoDeleteDays = soNgayTuDongXoaDuLieu,
                DiskFullDeleteGb = dungLuongXoaTran,
                DoorHoldSeconds = thoiGianGiuMoCua,
                ProcessedFacesShown = soKMXuLyHienThi,
                AlertFacesShown = soKMCanhBaoHienThi,
                MaskServicePort = congServiceKhauTrang,
                ComputerIp = ipMayTinh ?? "",
                UsePreciseTimer = isSuDungTimerChinhXac,
                FaceApi = Endpoint(apiFaceIP, apiFacePort, apiFaceKey, apiFacePath),
                FaceEmotionApi = Endpoint(apiFaceEmotionIP, apiFaceEmotionPort, apiFaceEmotionKey, apiFaceEmotionPath),
                HeadApi = Endpoint(apiHeadIP, apiHeadPort, apiHeadKey, apiHeadPath),
                WeaponApi = Endpoint(apiVuKhiIP, apiVuKhiPort, apiVuKhiKey, apiVuKhiPath),
                SigLIPApi = Endpoint(apiSigLIPIP, apiSigLIPPort, apiSigLIPKey, ""),
                SigLIPTimeoutMs = siglipTimeoutMs,
                FightApi = Endpoint(apiDanhNhauIP, apiDanhNhauPort, apiDanhNhauKey, apiDanhNhauPath),
                PoseApi = Endpoint(apiPoseIP, apiPosePort, apiPoseKey, apiPosePath),
                PlateApi = Endpoint(apiBienSoIP, apiBienSoPort, apiBienSoKey, apiBienSoPath),
                RememberLogin = new RememberLoginSettings
                {
                    Enabled = rememberLogin,
                    Login = login ?? "",
                    PasswordProtected = rememberLogin ? LocalSecret.Protect(password) : "",
                },
                Layout = new PanelLayoutSettings
                {
                    CameraPanel = rongPanelCamera,
                    ObjectPanel = caoPanelDoiTuong,
                    FacePanel = rongPanelKhuonMat,
                    PlatePanel = rongPanelBienSo,
                },
            };
        }

        // Ghi appsettings.json vÃ  cáº¥u hÃ¬nh / bá»‘ cá»¥c cá»§a mÃ¡y xá»­ lÃ½ lÃªn CSDL
        public void SaveAppSettingFile()
        {
            LuuCauHinhMay();
            GhiFileCauHinh();
        }

        void GhiFileCauHinh()
        {
            try
            {
                AppSettingsFile.SaveLocal(appSettingsFile, ToAppSettings().RememberLogin, daNapCauHinhMay, aiMaxRequestsPerServer, duongDanVlc);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong GhiFileCauHinh", ex);
            }
        }
        #endregion
    }
}
