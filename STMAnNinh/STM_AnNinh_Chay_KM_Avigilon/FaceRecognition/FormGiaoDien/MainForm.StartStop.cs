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
using STM_AnNinh.ObjectControl;

#endregion

namespace STM_AnNinh
{
    public partial class MainForm
    {
        #region START STOP
        ucCamera[] ucCameras = new ucCamera[10] {new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(),
                                                 new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera() };
        public const int maxCamera = 10;
        // start lane
        private void StartCamera()
        {
            try
            {
                ucCameras = new ucCamera[10] {new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(),
                                                 new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera() };

                int index = 0;
                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        ChayCameraTaiKhung(i, index, KhungCamera()[index]);
                        index++;
                    }

                    // start io device
                    StartIODevice(i);
                }
                //if (MainForm.configs.oemInfo != "")
                //{
                //    panelCam5.BackColor = Color.White;
                //    panelCam5.BackgroundImage = Image.FromFile(MainForm.configs.oemLogoFilePath);
                //    panelCam5.BackgroundImageLayout = ImageLayout.Zoom;
                //}
                //else
                //{
                //panelCam4.BackgroundImage = Properties.Resources.logo2;
                //panelCam4.BackgroundImageLayout = ImageLayout.Zoom;
                //}

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void MainForm_NhanDangBSCompleteEvent(object sender, List<KetQuaObjectAI> listKQBienSos)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiBSLenGiaoDien(listKQBienSos));
            }
        }

        private void MainForm_NhanDangRoiDiCompleteEvent(object sender, KetQuaObjectAI kqRoiDi)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqRoiDi, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangNgaCompleteEvent(object sender, KetQuaObjectAI kqNga)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqNga, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangKhauTrangKinhCompleteEvent(object sender, KetQuaObjectAI kqAnNinh)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqAnNinh, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangKhoiChayCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong, "khoichay.wav"));
            }
        }

        private void MainForm_NhanDangDDCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangVCCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong, "vungcam.wav"));
            }
        }
        private Control[] KhungCamera()
        {
            return new Control[] { panelCam1, panelCam2, panelCam3, panelCam4, panelCam5,
                                   panelCam6, panelCam7, panelCam8, panelCam9, panelCam10 };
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
            ucCameras[i].indexCamera = i;
            ucCameras[i].CurrentCamera = configs.cameras[i];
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

            int viTri = Array.IndexOf(KhungCamera(), khung);
            var dongHo = System.Diagnostics.Stopwatch.StartNew();
            HuySuKienCamera(cu);
            cu.StopAnalyze();
            cu.SignalToStop();
            cu.Stop();
            khung.Controls.Remove(cu);
            Configuration.logger.Information("Ngắt camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");

            try
            {
                luu();
            }
            finally
            {
                dongHo.Restart();
                ucCameras[i] = new ucCamera();
                ChayCameraTaiKhung(i, viTri, khung);
                Configuration.logger.Information("Chạy lại camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");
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
                //StaticPool.isCoVungCam = false;
                //StaticPool.isCoDanhNhau = false;
                //StaticPool.isCoDamDong = false;
                int index = 0;

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        HuySuKienCamera(ucCameras[i]);
                        ucCameras[i].StopAnalyze();
                    }

                    // stop io device
                    StopIODevice(i);
                }

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        var dongHo = System.Diagnostics.Stopwatch.StartNew();
                        ucCameras[i].SignalToStop();
                        Configuration.logger.Information("Gửi tín hiệu dừng camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");
                    }
                }

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        var dongHo = System.Diagnostics.Stopwatch.StartNew();
                        ucCameras[i].Stop();
                        Configuration.logger.Information("Ngắt camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");
                    }
                }

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        if (index == 0)
                            panelCam1.Controls.Clear();
                        else if (index == 1)
                            panelCam2.Controls.Clear();
                        else if (index == 2)
                            panelCam3.Controls.Clear();
                        else if (index == 3)
                            panelCam4.Controls.Clear();
                        else if (index == 4)
                            panelCam5.Controls.Clear();
                        else if (index == 5)
                            panelCam6.Controls.Clear();
                        else if (index == 6)
                            panelCam7.Controls.Clear();
                        else if (index == 7)
                            panelCam8.Controls.Clear();
                        else if (index == 8)
                            panelCam9.Controls.Clear();
                        else if (index == 9)
                            panelCam10.Controls.Clear();
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        public static MqttClient_Publisher mqtt_publisher = new MqttClient_Publisher();

        private void StartMqttClient()
        {
            try
            {
                //if (File.Exists(configs.fileCauHinh))
                //{
                //    string docFile = File.ReadAllText(configs.fileCauHinh);
                //    if (docFile != "")
                //    {
                //        configs.view100CauHinh = JsonConvert.DeserializeObject<View100CauHinh>(docFile);
                //    }
                //}

                configs.DeleteSnapshotTempFiles();

                if (configs.thongTinMQTTServer.isSuDungMQTT)
                {
                    // mqtt pulisher
                    mqtt_publisher.ServerIP = configs.thongTinMQTTServer.serverIP;
                    mqtt_publisher.serverPort = configs.thongTinMQTTServer.serverPort;
                    mqtt_publisher.Start();
                    //timerLiveImage.Start();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void StopMqttClient()
        {
            try
            {
                if (configs.thongTinMQTTServer.isSuDungMQTT)
                {
                    // mqtt pulisher
                    mqtt_publisher.Stop();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion
    }
}
