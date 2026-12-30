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
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Core.Services
{
    public static class CameraSetupService
    {
        #region Camera config
        // Cáº¥u hÃ¬nh camera lÆ°u trong PostgreSQL (tbl_cameras) theo tá»«ng mÃ¡y xá»­ lÃ½ (idMayTinh).
        // idMayTinh = mÃ¡y xá»­ lÃ½ chá»n trong form Cáº¥u hÃ¬nh CSDL (connections.json), báº£ng do migration táº¡o.
        static string CamName(Camera c)
        {
            try { var p = c.GetType().GetProperty("Name"); return (p != null ? Convert.ToString(p.GetValue(c, null)) : "") ?? ""; } catch { return ""; }
        }

        public static void LoadCameraConfigFile()
        {
            try
            {
                if (DatabaseBootstrap.Current != null && DatabaseBootstrap.Current.MachineId.HasValue)
                    AppState.configs.idMayTinh = DatabaseBootstrap.Current.MachineId.Value;

                var oHienThi = new Dictionary<int, int>();
                if (!CameraRepository.LoadCameras(AppState.configs.db, AppState.configs.idMayTinh, AppState.configs.cameras, oHienThi))
                    AppLog.Add(LogType.Error, LogModule.Camera, "KhÃ´ng Ä‘á»c Ä‘Æ°á»£c cáº¥u hÃ¬nh camera tá»« DB", data: new { lastDbError = AppState.Database.LastError });
                else
                    AppState.configs.oHienThiCamera = oHienThi;

                // Description chá»‰ dÃ¹ng cho URL snapshot (chá»©a "http"). Dá»¯ liá»‡u cÅ© cÃ³ thá»ƒ cÃ²n sÃ³t
                // chuá»—i mÃ´ táº£ nguá»“n video (vd "D:\...\TEST.mp4 - [ VideoFile ]") -> xÃ³a rá»—ng vÃ  ghi láº¡i DB cho gá»n
                bool daDonDescription = false;
                for (int i = 0; i < AppState.configs.cameras.Count; i++)
                {
                    string moTa = AppState.configs.cameras[i].Description;
                    if (!string.IsNullOrEmpty(moTa) && !moTa.Contains("http"))
                    {
                        AppState.configs.cameras[i].Description = "";
                        daDonDescription = true;
                    }
                }
                if (daDonDescription)
                {
                    AppLog.Add(LogType.Info, LogModule.Camera, "ÄÃ£ xÃ³a Description khÃ´ng pháº£i URL cá»§a camera vÃ  ghi láº¡i DB");
                    SaveCameraConfigFile();
                }

                // ghi log nguá»“n cá»§a tá»«ng camera Ä‘á»ƒ dá»… kiá»ƒm tra khi camera khÃ´ng cháº¡y (khÃ´ng ghi máº­t kháº©u)
                for (int i = 0; i < AppState.configs.cameras.Count; i++)
                    AppLog.Add(LogType.Info, LogModule.Camera, "Cáº¥u hÃ¬nh camera", data: new { cameraNo = (i + 1), enable = AppState.configs.cameras[i].Enable, type = AppState.configs.cameras[i].CameraType.ToString(), source = AppState.configs.cameras[i].VideoSource });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong LoadCameraConfigFile", ex);
            }
        }

        /// <summary>LÆ°u xuá»‘ng DB vá»›i camera thá»© index Ä‘Æ°á»£c thay báº±ng cauHinhMoi, khÃ´ng Ä‘á»¥ng Ä‘á»‘i tÆ°á»£ng camera Ä‘ang cháº¡y.
        /// Tráº£ vá» false (Ä‘Ã£ bÃ¡o lá»—i) náº¿u khÃ´ng lÆ°u Ä‘Æ°á»£c.</summary>
        public static bool LuuCameraThayThe(int index, Camera cauHinhMoi)
        {
            try
            {
                var ds = new CameraList();
                for (int i = 0; i < AppState.configs.cameras.Count; i++)
                    ds.Add(i == index ? cauHinhMoi : AppState.configs.cameras[i]);

                if (CameraRepository.SaveAll(AppState.configs.db, AppState.configs.idMayTinh, ds))
                {
                    object old = index >= 0 && index < AppState.configs.cameras.Count ? (object)AppState.configs.cameras[index] : null;
                    ActivityLog.Record("camera", "camera.update", "Sá»­a cáº¥u hÃ¬nh camera " + CamName(cauHinhMoi), target: CamName(cauHinhMoi), permission: "camera.manage", detail: new { changes = ActivityLog.Diff(old, cauHinhMoi) });
                    return true;
                }

                AppLog.Add(LogType.Error, LogModule.Camera, "KhÃ´ng lÆ°u Ä‘Æ°á»£c cáº¥u hÃ¬nh camera vÃ o DB", data: new { lastDbError = AppState.Database.LastError });
                ErrorReporter.Report("KhÃ´ng lÆ°u Ä‘Æ°á»£c cáº¥u hÃ¬nh camera vÃ o CSDL.");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong LuuCameraThayThe", ex);
                ErrorReporter.Report(UserError.Text(ex));
            }
            return false;
        }

        public static void SaveCameraConfigFile()
        {
            try
            {
                if (!CameraRepository.SaveAll(AppState.configs.db, AppState.configs.idMayTinh, AppState.configs.cameras))
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "KhÃ´ng lÆ°u Ä‘Æ°á»£c cáº¥u hÃ¬nh camera vÃ o DB", data: new { lastDbError = AppState.Database.LastError });
                    ErrorReporter.Report("KhÃ´ng lÆ°u Ä‘Æ°á»£c cáº¥u hÃ¬nh camera vÃ o CSDL.");
                }
                else ActivityLog.Record("camera", "camera.save", "LÆ°u cáº¥u hÃ¬nh " + AppState.configs.cameras.Count + " camera", permission: "camera.manage", detail: new { cameras = AppState.configs.cameras.Count });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong SaveCameraConfigFile", ex);
                ErrorReporter.Report(UserError.Text(ex));
            }
        }
        /// <summary>Ghi Ã´ hiá»ƒn thá»‹ cá»§a camera (ID camera â†’ Ã´, null = tá»± xáº¿p) cho mÃ¡y Ä‘ang cháº¡y vÃ  cáº­p nháº­t bá»™ nhá»›.</summary>
        public static bool LuuOHienThiCamera(IDictionary<int, int?> slots)
        {
            if (!CameraRepository.SaveDisplaySlots(AppState.configs.db, AppState.configs.idMayTinh, slots))
                return false;
            var moi = new Dictionary<int, int>(AppState.configs.oHienThiCamera);
            foreach (KeyValuePair<int, int?> kv in slots)
            {
                if (kv.Value.HasValue) moi[kv.Key] = kv.Value.Value;
                else moi.Remove(kv.Key);
            }
            AppState.configs.oHienThiCamera = moi;
            ActivityLog.Record("camera", "camera.layout", "Äá»•i Ã´ hiá»ƒn thá»‹ camera", permission: "camera.manage", detail: new { slots = slots.Count });
            return true;
        }

        /// <summary>
        /// MÃ¡y tÃ­nh nÃ y chuyá»ƒn sang cháº¡y mÃ¡y xá»­ lÃ½ khÃ¡c: chá»‰ ghi connections.json (camera cá»§a cáº£ hai mÃ¡y giá»¯ nguyÃªn trong DB).
        /// idMayTinh Ä‘ang cháº¡y khÃ´ng Ä‘á»•i; pháº£i khá»Ÿi Ä‘á»™ng láº¡i Ä‘á»ƒ náº¡p camera cá»§a mÃ¡y má»›i.
        /// Chuyá»ƒn camera giá»¯a cÃ¡c mÃ¡y lÃ m á»Ÿ danh má»¥c mÃ¡y xá»­ lÃ½ (frmMayXuLy).
        /// Tráº£ vá» false khi khÃ´ng ghi Ä‘Æ°á»£c (chÆ°a cÃ³ káº¿t ná»‘i, Ä‘ang cháº¡y Ä‘Ãºng mÃ¡y, hoáº·c lá»—i ghi) â€” ngÆ°á»i gá»i khÃ´ng Ä‘Æ°á»£c
        /// bÃ¡o thÃ nh cÃ´ng; lá»—i ghi do ConnectionConfigStore.Save nÃ©m lÃªn Ä‘á»ƒ form hiá»‡n thÃ´ng bÃ¡o.
        /// </summary>
        public static bool DoiMayXuLy(int machineId)
        {
            ConnectionConfig cc = DatabaseBootstrap.Current;
            if (cc == null)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Äá»•i mÃ¡y xá»­ lÃ½ khÃ´ng thá»±c hiá»‡n Ä‘Æ°á»£c: chÆ°a cÃ³ káº¿t ná»‘i CSDL", data: new { to = machineId });
                return false;
            }
            ConnectionConfig moi = ConnectionConfigStore.Load() ?? cc.Clone();
            if (moi.MachineId == machineId)
                return false;
            moi.MachineId = machineId;
            // khÃ´ng Ä‘á»•i DatabaseBootstrap.Current: phiÃªn Ä‘ang cháº¡y váº«n lÃ  mÃ¡y cÅ© (náº¡p láº¡i camera giá»¯a chá»«ng khÃ´ng láº«n mÃ¡y)
            ConnectionConfigStore.Save(moi);
            ActivityLog.Record("config", "machine.change", "Äá»•i mÃ¡y xá»­ lÃ½ cá»§a mÃ¡y tÃ­nh nÃ y tá»« " + AppState.configs.idMayTinh + " sang " + machineId, permission: "system.connection", detail: new { from = AppState.configs.idMayTinh, to = machineId });
            AppLog.Add(LogType.Info, LogModule.Camera, "Äá»•i mÃ¡y xá»­ lÃ½ cá»§a mÃ¡y tÃ­nh nÃ y (Ã¡p dá»¥ng sau khi khá»Ÿi Ä‘á»™ng láº¡i)", data: new { from = AppState.configs.idMayTinh, to = machineId });
            return true;
        }
        #endregion
    }
}
