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

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region Camera config
        // Cấu hình camera / thiết bị IO lưu trong PostgreSQL (tbl_cameras, tbl_io_devices) theo từng máy (idMayTinh).
        // idMayTinh lưu cục bộ trong configFile/machine.config (phải biết trước khi đọc cấu hình camera từ DB)
        public void LoadCameraConfigFile()
        {
            try
            {
                idMayTinh = CameraRepository.LoadMachineId(configDirectory);

                CameraRepository.EnsureTables(db);

                if (!CameraRepository.LoadCameras(db, idMayTinh, cameras))
                    logger.Error("Không đọc được cấu hình camera từ DB: " + lastDbError);
                if (!CameraRepository.LoadIODevices(db, idMayTinh, ioDevices))
                    logger.Error("Không đọc được cấu hình thiết bị IO từ DB: " + lastDbError);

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
                    logger.Information("Đã xóa Description không phải URL của camera và ghi lại DB");
                    SaveCameraConfigFile();
                }

                // ghi log nguồn của từng camera để dễ kiểm tra khi camera không chạy (không ghi mật khẩu)
                for (int i = 0; i < cameras.Count; i++)
                    logger.Information("Camera " + (i + 1) + ": enable=" + cameras[i].Enable + ", type=" + cameras[i].CameraType + ", source=" + cameras[i].VideoSource);
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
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

                CameraRepository.SaveMachineId(configDirectory, idMayTinh);
                if (CameraRepository.SaveAll(db, idMayTinh, ds, ioDevices))
                    return true;

                logger.Error("Không lưu được cấu hình camera vào DB: " + lastDbError);
                MessageBox.Show("Không lưu được cấu hình camera vào CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                MessageBox.Show(ex.ToString());
            }
            return false;
        }

        public void SaveCameraConfigFile()
        {
            try
            {
                CameraRepository.SaveMachineId(configDirectory, idMayTinh);

                if (!CameraRepository.SaveAll(db, idMayTinh, cameras, ioDevices))
                {
                    logger.Error("Không lưu được cấu hình camera vào DB: " + lastDbError);
                    MessageBox.Show("Không lưu được cấu hình camera vào CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion
    }
}
