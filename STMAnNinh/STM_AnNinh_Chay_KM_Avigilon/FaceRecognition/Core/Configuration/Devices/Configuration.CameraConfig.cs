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

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region Camera config
        // Cấu hình camera / thiết bị IO lưu trong PostgreSQL (tbl_cameras, tbl_io_devices) theo từng máy xử lý (idMayTinh).
        // idMayTinh = máy xử lý chọn trong form Cấu hình CSDL (connection.json), bảng do migration tạo.
        public void LoadCameraConfigFile()
        {
            try
            {
                if (DatabaseBootstrap.Current != null && DatabaseBootstrap.Current.MachineId.HasValue)
                    idMayTinh = DatabaseBootstrap.Current.MachineId.Value;

                var oHienThi = new Dictionary<int, int>();
                if (!CameraRepository.LoadCameras(db, idMayTinh, cameras, oHienThi))
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không đọc được cấu hình camera từ DB", data: new { lastDbError = Database.LastError });
                else
                    oHienThiCamera = oHienThi;
                if (!CameraRepository.LoadIODevices(db, idMayTinh, ioDevices))
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không đọc được cấu hình thiết bị IO từ DB", data: new { lastDbError = Database.LastError });

                // Description chỉ dùng cho URL snapshot (chứa "http"). Dữ liệu cũ có thể còn sót
                // chuỗi mô tả nguồn video (vd "D:\...\TEST.mp4 - [ VideoFile ]") -> xóa rỗng và ghi lại DB cho gọn
                bool daDonDescription = false;
                for (int i = 0; i < cameras.Count; i++)
                {
                    string moTa = cameras[i].Description;
                    if (!string.IsNullOrEmpty(moTa) && !moTa.Contains("http"))
                    {
                        cameras[i].Description = "";
                        daDonDescription = true;
                    }
                }
                if (daDonDescription)
                {
                    AppLog.Add(LogType.Info, LogModule.Camera, "Đã xóa Description không phải URL của camera và ghi lại DB");
                    SaveCameraConfigFile();
                }

                // ghi log nguồn của từng camera để dễ kiểm tra khi camera không chạy (không ghi mật khẩu)
                for (int i = 0; i < cameras.Count; i++)
                    AppLog.Add(LogType.Info, LogModule.Camera, "Cấu hình camera", data: new { cameraNo = (i + 1), enable = cameras[i].Enable, type = cameras[i].CameraType.ToString(), source = cameras[i].VideoSource });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadCameraConfigFile", ex);
            }
        }

        /// <summary>Lưu xuống DB với camera thứ index được thay bằng cauHinhMoi, không đụng đối tượng camera đang chạy.
        /// Trả về false (đã báo lỗi) nếu không lưu được.</summary>
        public bool LuuCameraThayThe(int index, Camera cauHinhMoi)
        {
            try
            {
                var ds = new CameraList();
                for (int i = 0; i < cameras.Count; i++)
                    ds.Add(i == index ? cauHinhMoi : cameras[i]);

                if (CameraRepository.SaveAll(db, idMayTinh, ds, ioDevices))
                    return true;

                AppLog.Add(LogType.Error, LogModule.Camera, "Không lưu được cấu hình camera vào DB", data: new { lastDbError = Database.LastError });
                MessageBox.Show("Không lưu được cấu hình camera vào CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LuuCameraThayThe", ex);
                MessageBox.Show(ex.ToString());
            }
            return false;
        }

        public void SaveCameraConfigFile()
        {
            try
            {
                if (!CameraRepository.SaveAll(db, idMayTinh, cameras, ioDevices))
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không lưu được cấu hình camera vào DB", data: new { lastDbError = Database.LastError });
                    MessageBox.Show("Không lưu được cấu hình camera vào CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong SaveCameraConfigFile", ex);
                MessageBox.Show(ex.ToString());
            }
        }
        /// <summary>Ghi ô hiển thị của camera (ID camera → ô, null = tự xếp) cho máy đang chạy và cập nhật bộ nhớ.</summary>
        public bool LuuOHienThiCamera(IDictionary<int, int?> slots)
        {
            if (!CameraRepository.SaveDisplaySlots(db, idMayTinh, slots))
                return false;
            var moi = new Dictionary<int, int>(oHienThiCamera);
            foreach (KeyValuePair<int, int?> kv in slots)
            {
                if (kv.Value.HasValue) moi[kv.Key] = kv.Value.Value;
                else moi.Remove(kv.Key);
            }
            oHienThiCamera = moi;
            return true;
        }

        /// <summary>
        /// Máy tính này chuyển sang chạy máy xử lý khác: chỉ ghi connection.json (camera của cả hai máy giữ nguyên trong DB).
        /// idMayTinh đang chạy không đổi; phải khởi động lại để nạp camera của máy mới.
        /// Chuyển camera giữa các máy làm ở danh mục máy xử lý (frmMayXuLy).
        /// </summary>
        public void DoiMayXuLy(int machineId)
        {
            ConnectionConfig cc = DatabaseBootstrap.Current;
            if (cc == null)
                return;
            ConnectionConfig moi = ConnectionConfigStore.Load() ?? cc.Clone();
            if (moi.MachineId == machineId)
                return;
            moi.MachineId = machineId;
            // không đổi DatabaseBootstrap.Current: phiên đang chạy vẫn là máy cũ (nạp lại camera giữa chừng không lẫn máy)
            ConnectionConfigStore.Save(moi);
            AppLog.Add(LogType.Info, LogModule.Camera, "Đổi máy xử lý của máy tính này (áp dụng sau khi khởi động lại)", data: new { from = idMayTinh, to = machineId });
        }
        #endregion
    }
}
