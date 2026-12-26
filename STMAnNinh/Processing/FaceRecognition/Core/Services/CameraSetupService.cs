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
        // Cấu hình camera / thiết bị IO lưu trong PostgreSQL (tbl_cameras, tbl_io_devices) theo từng máy xử lý (idMayTinh).
        // idMayTinh = máy xử lý chọn trong form Cấu hình CSDL (connections.json), bảng do migration tạo.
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
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không đọc được cấu hình camera từ DB", data: new { lastDbError = AppState.Database.LastError });
                else
                    AppState.configs.oHienThiCamera = oHienThi;
                if (!CameraRepository.LoadIODevices(AppState.configs.db, AppState.configs.idMayTinh, AppState.configs.ioDevices))
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không đọc được cấu hình thiết bị IO từ DB", data: new { lastDbError = AppState.Database.LastError });

                // Description chỉ dùng cho URL snapshot (chứa "http"). Dữ liệu cũ có thể còn sót
                // chuỗi mô tả nguồn video (vd "D:\...\TEST.mp4 - [ VideoFile ]") -> xóa rỗng và ghi lại DB cho gọn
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
                    AppLog.Add(LogType.Info, LogModule.Camera, "Đã xóa Description không phải URL của camera và ghi lại DB");
                    SaveCameraConfigFile();
                }

                // ghi log nguồn của từng camera để dễ kiểm tra khi camera không chạy (không ghi mật khẩu)
                for (int i = 0; i < AppState.configs.cameras.Count; i++)
                    AppLog.Add(LogType.Info, LogModule.Camera, "Cấu hình camera", data: new { cameraNo = (i + 1), enable = AppState.configs.cameras[i].Enable, type = AppState.configs.cameras[i].CameraType.ToString(), source = AppState.configs.cameras[i].VideoSource });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadCameraConfigFile", ex);
            }
        }

        /// <summary>Lưu xuống DB với camera thứ index được thay bằng cauHinhMoi, không đụng đối tượng camera đang chạy.
        /// Trả về false (đã báo lỗi) nếu không lưu được.</summary>
        public static bool LuuCameraThayThe(int index, Camera cauHinhMoi)
        {
            try
            {
                var ds = new CameraList();
                for (int i = 0; i < AppState.configs.cameras.Count; i++)
                    ds.Add(i == index ? cauHinhMoi : AppState.configs.cameras[i]);

                if (CameraRepository.SaveAll(AppState.configs.db, AppState.configs.idMayTinh, ds, AppState.configs.ioDevices))
                {
                    object old = index >= 0 && index < AppState.configs.cameras.Count ? (object)AppState.configs.cameras[index] : null;
                    ActivityLog.Record("camera", "camera.update", "Sửa cấu hình camera " + CamName(cauHinhMoi), target: CamName(cauHinhMoi), permission: "camera.manage", detail: new { changes = ActivityLog.Diff(old, cauHinhMoi) });
                    return true;
                }

                AppLog.Add(LogType.Error, LogModule.Camera, "Không lưu được cấu hình camera vào DB", data: new { lastDbError = AppState.Database.LastError });
                ErrorReporter.Report("Không lưu được cấu hình camera vào CSDL.");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LuuCameraThayThe", ex);
                ErrorReporter.Report(UserError.Text(ex));
            }
            return false;
        }

        public static void SaveCameraConfigFile()
        {
            try
            {
                if (!CameraRepository.SaveAll(AppState.configs.db, AppState.configs.idMayTinh, AppState.configs.cameras, AppState.configs.ioDevices))
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không lưu được cấu hình camera vào DB", data: new { lastDbError = AppState.Database.LastError });
                    ErrorReporter.Report("Không lưu được cấu hình camera vào CSDL.");
                }
                else ActivityLog.Record("camera", "camera.save", "Lưu cấu hình " + AppState.configs.cameras.Count + " camera", permission: "camera.manage", detail: new { cameras = AppState.configs.cameras.Count });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong SaveCameraConfigFile", ex);
                ErrorReporter.Report(UserError.Text(ex));
            }
        }
        /// <summary>Ghi ô hiển thị của camera (ID camera → ô, null = tự xếp) cho máy đang chạy và cập nhật bộ nhớ.</summary>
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
            ActivityLog.Record("camera", "camera.layout", "Đổi ô hiển thị camera", permission: "camera.manage", detail: new { slots = slots.Count });
            return true;
        }

        /// <summary>
        /// Máy tính này chuyển sang chạy máy xử lý khác: chỉ ghi connections.json (camera của cả hai máy giữ nguyên trong DB).
        /// idMayTinh đang chạy không đổi; phải khởi động lại để nạp camera của máy mới.
        /// Chuyển camera giữa các máy làm ở danh mục máy xử lý (frmMayXuLy).
        /// Trả về false khi không ghi được (chưa có kết nối, đang chạy đúng máy, hoặc lỗi ghi) — người gọi không được
        /// báo thành công; lỗi ghi do ConnectionConfigStore.Save ném lên để form hiện thông báo.
        /// </summary>
        public static bool DoiMayXuLy(int machineId)
        {
            ConnectionConfig cc = DatabaseBootstrap.Current;
            if (cc == null)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Đổi máy xử lý không thực hiện được: chưa có kết nối CSDL", data: new { to = machineId });
                return false;
            }
            ConnectionConfig moi = ConnectionConfigStore.Load() ?? cc.Clone();
            if (moi.MachineId == machineId)
                return false;
            moi.MachineId = machineId;
            // không đổi DatabaseBootstrap.Current: phiên đang chạy vẫn là máy cũ (nạp lại camera giữa chừng không lẫn máy)
            ConnectionConfigStore.Save(moi);
            ActivityLog.Record("config", "machine.change", "Đổi máy xử lý của máy tính này từ " + AppState.configs.idMayTinh + " sang " + machineId, permission: "system.connection", detail: new { from = AppState.configs.idMayTinh, to = machineId });
            AppLog.Add(LogType.Info, LogModule.Camera, "Đổi máy xử lý của máy tính này (áp dụng sau khi khởi động lại)", data: new { from = AppState.configs.idMayTinh, to = machineId });
            return true;
        }
        #endregion
    }
}
