#region Using 
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using RestSharp;
using ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using OfficeOpenXml.FormulaParsing.ExpressionGraph.FunctionCompilers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Cameras;
using STM_AnNinh.Core;
using STM_AnNinh.Integration.Mqtt;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        #region START STOP
        // ucCameras[i] ứng với AppState.configs.cameras[i]; null = camera tắt / không có ô hiển thị
        ucCamera[] ucCameras = new ucCamera[0];

        // start lane
        private void StartCamera()
        {
            try
            {
                // camera đã ngắt nên dựng lại lưới (nếu bố cục đổi) không mất hình
                DungLuoiCamera();

                int soCamera = AppState.configs.cameras.Count;
                ucCameras = new ucCamera[soCamera];
                int[] oCamera = XepOCamera();
                var khongHienThi = new List<string>();

                // thứ tự camera đang chạy = kênh API trên máy chủ AI (NhanDangKhuonMatAI0, 1...), như trước
                int kenhApi = 0;
                for (int i = 0; i < soCamera; i++)
                {
                    if (!AppState.configs.cameras[i].Enable)
                        continue;
                    if (oCamera[i] < 0)
                    {
                        khongHienThi.Add((i + 1).ToString("00"));
                        continue;
                    }
                    ucCameras[i] = new ucCamera();
                    ChayCameraTaiKhung(i, kenhApi, khungCameras[oCamera[i]]);
                    kenhApi++;
                }

                if (khongHienThi.Count > 0)
                    AppLog.Add(LogType.Warning, LogModule.UI, "Lưới video không đủ ô, một số camera không chạy", data: new { cells = khungCameras.Count, skipped = string.Join(", ", khongHienThi) });
                if (kenhApi > 10)
                    AppLog.Add(LogType.Warning, LogModule.UI, "Máy chủ AI cần đủ kênh NhanDang cho số camera đang chạy", data: new { cameraCount = kenhApi });

                // start io device
                for (int i = 0; i < AppState.configs.ioDevices.Length; i++)
                    StartIODevice(i);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong StartCamera", ex);
            }
        }

        private void MainForm_NhanDangBSCompleteEvent(object sender, List<KetQuaObjectAI> listKQBienSos)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(listKQBienSos);
                List<KetQuaObjectAI> banSao = listKQBienSos != null ? listKQBienSos.ToList() : null;
                QueueRealtimeUi("HienThiBSLenGiaoDien", () => HienThiBSLenGiaoDien(banSao));
            }
        }

        private void MainForm_NhanDangRoiDiCompleteEvent(object sender, KetQuaObjectAI kqRoiDi)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqRoiDi);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqRoiDi, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangNgaCompleteEvent(object sender, KetQuaObjectAI kqNga)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqNga);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqNga, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangCamCheCompleteEvent(object sender, KetQuaObjectAI kqCamChe)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqCamChe);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqCamChe, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangKhauTrangKinhCompleteEvent(object sender, KetQuaObjectAI kqAnNinh)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqAnNinh);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqAnNinh, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangKhoiChayCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqDamDong);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqDamDong, kqDamDong.LoaiBaoCao == "vu_khi" ? "redalert.wav" : "khoichay.wav"));
            }
        }

        private void MainForm_NhanDangDDCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqDamDong);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqDamDong, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangVCCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(kqDamDong);
                QueueRealtimeUi("HienThiCanhBaoLenGiaoDien", () => HienThiCanhBaoLenGiaoDien(kqDamDong, "vungcam.wav"));
            }
        }
        // gắn ucCameras[i] vào khung trên giao diện rồi chạy camera i
        private void ChayCameraTaiKhung(int i, int viTri, Control khung)
        {
            ucCameras[i].APIIndex = viTri;
            khung.Controls.Add(ucCameras[i]);
            ucCameras[i].Dock = DockStyle.Fill;
            ucCameras[i].NhanDangKMCompleteEvent += MainForm_NhanDangKMCompleteEvent;
            ucCameras[i].NhanDangBSCompleteEvent += MainForm_NhanDangBSCompleteEvent;
            ucCameras[i].NhanDangDamDongCompleteEvent += MainForm_NhanDangDDCompleteEvent;
            ucCameras[i].NhanDangVungCamCompleteEvent += MainForm_NhanDangVCCompleteEvent;
            ucCameras[i].NhanDangKhoiChayCompleteEvent += MainForm_NhanDangKhoiChayCompleteEvent;
            ucCameras[i].NhanDangKhauTrangKinhCompleteEvent += MainForm_NhanDangKhauTrangKinhCompleteEvent;
            ucCameras[i].NhanDangNgaCompleteEvent += MainForm_NhanDangNgaCompleteEvent;
            ucCameras[i].NhanDangRoiDiCompleteEvent += MainForm_NhanDangRoiDiCompleteEvent;
            ucCameras[i].NhanDangCamCheCompleteEvent += MainForm_NhanDangCamCheCompleteEvent;
            ucCameras[i].indexCamera = i;
            ucCameras[i].CurrentCamera = AppState.configs.cameras[i];
            ucCameras[i].Start();
            ucCameras[i].StartAnalyze();
        }

        private void HuySuKienCamera(ucCamera uc)
        {
            uc.NhanDangKMCompleteEvent -= MainForm_NhanDangKMCompleteEvent;
            uc.NhanDangBSCompleteEvent -= MainForm_NhanDangBSCompleteEvent;
            uc.NhanDangKhoiChayCompleteEvent -= MainForm_NhanDangKhoiChayCompleteEvent;
            uc.NhanDangDamDongCompleteEvent -= MainForm_NhanDangDDCompleteEvent;
            uc.NhanDangVungCamCompleteEvent -= MainForm_NhanDangVCCompleteEvent;
            uc.NhanDangKhauTrangKinhCompleteEvent -= MainForm_NhanDangKhauTrangKinhCompleteEvent;
            uc.NhanDangNgaCompleteEvent -= MainForm_NhanDangNgaCompleteEvent;
            uc.NhanDangRoiDiCompleteEvent -= MainForm_NhanDangRoiDiCompleteEvent;
            uc.NhanDangCamCheCompleteEvent -= MainForm_NhanDangCamCheCompleteEvent;
        }

        // Chỉ ngắt camera i, chạy thao tác áp dụng cấu hình rồi chạy lại camera đó; các camera khác không bị gián đoạn.
        // Camera đang không chạy (tắt, hoặc đã ngắt toàn bộ) thì chỉ lưu.
        // Trả về mô tả lỗi nếu camera không chạy lại được, ngược lại null
        private string SuaMotCamera(int i, Action luu)
        {
            ucCamera cu = i >= 0 && i < ucCameras.Length ? ucCameras[i] : null;
            Control khung = cu == null ? null : cu.Parent;
            if (khung == null || cu.CurrentCamera == null)
            {
                luu();
                return null;
            }

            int viTri = cu.APIIndex;
            var dongHo = System.Diagnostics.Stopwatch.StartNew();
            HuySuKienCamera(cu);
            cu.StopAnalyze();
            cu.SignalToStop();
            cu.Stop();
            khung.Controls.Remove(cu);
            AppLog.Add(LogType.Info, LogModule.UI, "Ngắt camera", data: new { cameraNo = (i + 1), elapsedMs = dongHo.ElapsedMilliseconds });

            try
            {
                luu();
            }
            finally
            {
                dongHo.Restart();
                ucCameras[i] = new ucCamera();
                ChayCameraTaiKhung(i, viTri, khung);
                AppLog.Add(LogType.Info, LogModule.UI, "Chạy lại camera", data: new { cameraNo = (i + 1), elapsedMs = dongHo.ElapsedMilliseconds });
            }
            return ucCameras[i].LoiKhoiDong;
        }

        private void BaoLoiCameraKhoiDong()
        {
            var loi = new List<string>();
            for (int i = 0; i < ucCameras.Length; i++)
                if (ucCameras[i] != null && ucCameras[i].LoiKhoiDong != null)
                    loi.Add("Camera " + (i + 1).ToString("00") + ": " + ucCameras[i].LoiKhoiDong);
            if (loi.Count > 0)
                MessageBox.Show(this, "Không mở được camera:\r\n" + string.Join("\r\n", loi), "Lỗi camera",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // stop lane
        private void StopCamera()
        {
            try
            {
                // camera đang chạy = đã gắn vào một ô của lưới (không dựa vào Enable: cấu hình có thể đã đổi)
                var dangChay = new List<int>();
                for (int i = 0; i < ucCameras.Length; i++)
                    if (ucCameras[i] != null && ucCameras[i].Parent != null)
                        dangChay.Add(i);

                foreach (int i in dangChay)
                {
                    HuySuKienCamera(ucCameras[i]);
                    ucCameras[i].StopAnalyze();
                }

                // stop io device
                for (int i = 0; i < AppState.configs.ioDevices.Length; i++)
                    StopIODevice(i);

                foreach (int i in dangChay)
                {
                    var dongHo = System.Diagnostics.Stopwatch.StartNew();
                    ucCameras[i].SignalToStop();
                    AppLog.Add(LogType.Info, LogModule.UI, "Gửi tín hiệu dừng camera", data: new { cameraNo = (i + 1), elapsedMs = dongHo.ElapsedMilliseconds });
                }

                foreach (int i in dangChay)
                {
                    var dongHo = System.Diagnostics.Stopwatch.StartNew();
                    ucCameras[i].Stop();
                    AppLog.Add(LogType.Info, LogModule.UI, "Ngắt camera", data: new { cameraNo = (i + 1), elapsedMs = dongHo.ElapsedMilliseconds });
                }

                foreach (Panel khung in khungCameras)
                    khung.Controls.Clear();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong StopCamera", ex);
            }
        }

        public static MqttClient_Publisher mqtt_publisher = new MqttClient_Publisher();

        private void StartMqttClient()
        {
            try
            {
                ImageService.DeleteSnapshotTempFiles();

                if (AppState.configs.thongTinMQTTServer.isSuDungMQTT)
                {
                    // mqtt pulisher
                    var mqtt = STM_AnNinh.Core.Stores.ConnectionConfigStore.LoadMqtt();
                    if (mqtt == null || string.IsNullOrWhiteSpace(mqtt.Host))
                    {
                        AppLog.Add(LogType.Warning, LogModule.UI, "Đã bật đẩy sự kiện lên MQ nhưng chưa nhập máy chủ MQTT trong Cấu hình CSDL");
                        return;
                    }
                    mqtt_publisher.ServerIP = mqtt.Host;
                    mqtt_publisher.serverPort = mqtt.Port;
                    mqtt_publisher.ServerUserName = mqtt.Username;
                    mqtt_publisher.ServerPassword = mqtt.Password;
                    mqtt_publisher.UseTls = mqtt.UseTls;
                    mqtt_publisher.Start();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong StartMqttClient", ex);
            }
        }

        private void StopMqttClient()
        {
            try
            {
                if (AppState.configs.thongTinMQTTServer.isSuDungMQTT)
                {
                    // mqtt pulisher
                    mqtt_publisher.Stop();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong StopMqttClient", ex);
            }
        }
        #endregion
    }
}
