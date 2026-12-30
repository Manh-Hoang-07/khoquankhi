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
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using VexTile.ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Panels;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Maintenance;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Storage;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Integration.Elastic;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        #region timer status
        // timer show app status
        int countUpdate = 0;
        int countDongCanhBao = 0;

        bool isHienThiAnh = false;

        private DateTime lastTimeCheckStatus = DateTime.Now;

        private DateTime lastTimeRecycleImageFolder = DateTime.UtcNow;
        private DateTime lastTimeCheckAIServer = DateTime.UtcNow;
        int count_HienThongTin = 0;
        int count_HienDanhSachKhuonMat = 0;

        private bool dangTamHoanXuLy;
        private int dangNapLaiCauHinh;

        private async void TamHoanXuLyRoiChayLai()
        {
            dangTamHoanXuLy = true;
            try
            {
                StopCamera();
                await Task.Delay(5000);
                if (!StaticPool.prepareToRestartOrShutdown && !IsDisposed)
                    StartCamera();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Tạm hoãn xử lý", ex);
            }
            finally
            {
                dangTamHoanXuLy = false;
            }
        }

        /// <summary>
        /// Máy khác vừa đổi cấu hình (tbl_options.updated_at / camera_updated_at): đọc lại từ CSDL trên luồng nền,
        /// chỉ phần gán control chạy trên luồng giao diện. Trước đây toàn bộ (nhân viên, xe, camera...) đọc ngay trong timer giao diện.
        /// </summary>
        private async void NapLaiCauHinhNen()
        {
            try
            {
                string chuKyTruoc = ChuKyCamera();
                await Task.Run(() =>
                {
                    AppState.configs.LayThongTinKhaiBao();
                    AppState.configs.LoadAppSettingFile();
                    CameraSetupService.LoadCameraConfigFile();

                    AppState.configs.ptdt_a = (double)(AppState.configs.nguongScoreCaoNhat * 100 - AppState.configs.nguongScoreThapNhat * 100) / (100 - 50);
                    AppState.configs.ptdt_b = (double)(AppState.configs.nguongScoreThapNhat * 100 - AppState.configs.ptdt_a * 50);
                    AppState.configs.diemDoiChieuGH = (AppState.configs.nguongChonTrackbarDoiChieu * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
                    if (AppState.configs.nguongChonTrackbarDoiChieu2 > 0)
                        AppState.configs.diemDoiChieuGH2 = (AppState.configs.nguongChonTrackbarDoiChieu2 * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;

                    ImageService.DeleteSnapshotTempFiles();
                });

                if (IsDisposed || StaticPool.prepareToRestartOrShutdown)
                    return;
                // sau await đã trở về luồng giao diện
                chkGomNhomGiong.Checked = AppState.configs.isGomNhomDoiChieuGiong;
                chkGomNhomKhac.Checked = AppState.configs.isGomNhomDoiChieuKhac;
                DatLaiLayoutGiaoDien();

                // camera của máy này đổi (chuyển máy, bật/tắt, đổi nguồn, đổi ô) hoặc lưới đổi: chạy lại camera
                if (!dangTamHoanXuLy && !dangMoThietLapCamera && (ChuKyCamera() != chuKyTruoc || LuoiCameraDaDoi()))
                {
                    AppLog.Add(LogType.Info, LogModule.UI, "Danh sách camera / lưới video của máy đã đổi trên CSDL: chạy lại camera");
                    StopCamera();
                    StartCamera();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Nạp lại cấu hình", ex);
            }
            finally
            {
                Interlocked.Exchange(ref dangNapLaiCauHinh, 0);
            }
        }

        private async void timerStatus_Tick(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.isKichHienThongTinBS)
                    count_HienThongTin++;
                if (count_HienThongTin >= 5)
                {
                    count_HienThongTin = 0;
                    AppState.configs.isKichHienThongTinBS = false;
                }

                if (AppState.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao)
                    count_HienDanhSachKhuonMat++;
                if (count_HienDanhSachKhuonMat >= 60)
                {
                    count_HienDanhSachKhuonMat = 0;
                    AppState.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
                }

                if (StaticPool.isRestartAppByError)
                {
                    MainForm_FormClosing(null, null);
                }
                else
                {
                    isHienThiAnh = chkHienThiAnh.Checked;

                    #region tao thu muc anh đăng ký để các phần mềm client đăng ký được ảnh khuôn mặt
                    if (lastTimeCheckStatus.Date != DateTime.Now.Date)
                    {
                        ImageService.CreateImageFolder_DKXeThang();
                        lastTimeCheckStatus = DateTime.Now;
                    }
                    #endregion

                    #region check database connection + xóa file
                    databaseReconnectIndex++;
                    if (databaseReconnectIndex >= 6)
                    {
                        tsCountFileChoXoa.Text = "Delete: " + AppState.recycleController.FileToDeleteCount + "/" + AppState.recycleController.FolderToDeleteCount + "; " +
                            "Faces: " + EmployeeService.nhanViens.Count.ToString() + ", " +
                            "License plates: " + VehicleService.vehicles.Count.ToString();

                        databaseReconnectIndex = 0;
                        // start CaptureWorker
                        if (databaseWorker != null && !databaseWorker.IsBusy)
                            databaseWorker.RunWorkerAsync();
                    }
                    #endregion

                    #region reload database
                    countUpdate++;
                    if (countUpdate >= 30)
                    {
                        countUpdate = 0;
                        if (!backgroundWorkerReloadDatabase.IsBusy)
                            backgroundWorkerReloadDatabase.RunWorkerAsync();
                    }
                    #endregion

                    #region dong canh bao
                    countDongCanhBao++;
                    if (countDongCanhBao >= 3 && (AppState.configs.MaDuyNhat_DongCanhBao != "" || AppState.configs.IDEvent_DongCanhBao > -1))
                    {
                        countDongCanhBao = 0;
                        try
                        {
                            if (AppState.configs.MaDuyNhat_DongCanhBao != "")
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    if (faceKMControl != null && faceKMControl.MaUID == AppState.configs.MaDuyNhat_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
                                        AppState.configs.MaDuyNhat_DongCanhBao = "";
                                        AppState.configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    if (faceKMControl != null && faceKMControl.ObjectKM.IdEvent == AppState.configs.IDEvent_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
                                        AppState.configs.MaDuyNhat_DongCanhBao = "";
                                        AppState.configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerStatus_Tick", ex);
                        }
                    }

                    {
                        DateTime dt = DateTime.Now;
                        if (dt.Hour == 0 && dt.Minute == 0 && dt.Second <= 3)
                        {
                        }
                        else if (dt.Hour == 12 && dt.Minute == 0 && dt.Second <= 3)
                        {
#pragma warning disable CS4014 // bảo trì chạy nền có chủ đích, timer không chờ kết quả
                            Task.Run(() => DataMaintenance.Run());
#pragma warning restore CS4014
                        }
                    }
                    #endregion

                    #region xoa du lieu tu dong tu 22 den 23 gio
                    if (DateTime.UtcNow.Subtract(lastTimeRecycleImageFolder).TotalMinutes > 30)
                    {
                        if (!TuDongXoaDuLieuWorker.IsBusy)
                        {
                            lastTimeRecycleImageFolder = DateTime.UtcNow;
                            TuDongXoaDuLieuWorker.RunWorkerAsync();
                        }
                    }
                    #endregion

                    if (AppState.configs.thoigianTamHoanXuLy > DateTime.Now && !dangTamHoanXuLy)
                    {
                        // stop all lane, 5 giây sau chạy lại. Trước đây Thread.Sleep(5000) ngay trên luồng giao diện (đứng màn hình 5 giây)
                        AppState.configs.thoigianTamHoanXuLy = DateTime.Now.AddMinutes(-1);
                        TamHoanXuLyRoiChayLai();
                    }

                    #region isResetThongTin || isResetThongTinCamera
                    if ((isResetThongTin || isResetThongTinCamera) && Interlocked.CompareExchange(ref dangNapLaiCauHinh, 1, 0) == 0)
                    {
                        isResetThongTin = false;
                        isResetThongTinCamera = false;
                        NapLaiCauHinhNen();
                    }
                    #endregion

                    #region check ai server status

                    //    //if (!IsRunningkNodeJS())
                    //    //{
                    //    //    tsNodeServer.ForeColor = Color.Red;
                    //    //    callVBScipt(Application.StartupPath + @"\STM_AnNinh_NodeJS", "launchquie.vbs");
                    //    //}
                    //    //else
                    //    //{
                    //    //    tsNodeServer.ForeColor = Color.Green;
                    //    //}
                    #endregion
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerStatus_Tick", ex);
            }
        }

        private void tsFaceServer_Click(object sender, EventArgs e)
        {
        }

        private void tsANPRServer_Click(object sender, EventArgs e)
        {
        }

        private void tsHeadServer_Click(object sender, EventArgs e)
        {
        }

        private void tsNodeServer_Click(object sender, EventArgs e)
        {
            DialogResult resultButton = MessageBox.Show("Bật NodeJS để share ảnh", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultButton == DialogResult.Yes)
            {
                callVBScipt(Application.StartupPath + @"\STM_AnNinh_NodeJS", "launchquie.vbs");
            }
        }

        private static System.Diagnostics.Process proc = null;
        public static void StartWebClient(object obj)
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\STM_AnNinh_NodeJS\\app.js"))
                {
                    // create the ProcessStartInfo using "cmd" as the program to be run,
                    // and "/c " as the parameters.
                    // Incidentally, /c tells cmd that we want it to execute the command that follows,
                    // and then exit.
                    System.Diagnostics.ProcessStartInfo procStartInfo =
                        new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c node app.js");

                    procStartInfo.WorkingDirectory = Application.StartupPath + "\\STM_AnNinh_NodeJS";
                    // The following commands are needed to redirect the standard output.
                    // This means that it will be redirected to the Process.StandardOutput StreamReader.
                    procStartInfo.RedirectStandardOutput = true;
                    procStartInfo.UseShellExecute = false;
                    // Do not create the black window.
                    procStartInfo.CreateNoWindow = true;
                    // Now we create a process, assign its ProcessStartInfo and start it
                    proc = new System.Diagnostics.Process();
                    proc.StartInfo = procStartInfo;
                    proc.Start();
                    // Get the output into a string
                    string result = proc.StandardOutput.ReadToEnd();
                    // Display the command output.
                    Console.WriteLine(result);
                }
            }
            catch (Exception objException)
            {
                // Log the exception

                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi StartWebClient", objException);
            }
        }

        #region delete old data
        private void TuDongXoaDuLieuWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    //đưa danh sách thư mục xóa vào hàng đợi
                    //xoa du lieu theo ngay
                    if (AppState.configs.CheDoXoaDuLieu == 1)
                    {
                        DateTime deleteTo = DateTime.Now.AddDays(-AppState.configs.soNgayTuDongXoaDuLieu);

                        // quét mọi thư mục ngày đã quá hạn, kể cả các ngày bị lỡ khi máy tắt lâu
                        foreach (string root in StorageFolders.All())
                        {
                            try
                            {
                                string loiMang = UncCredentials.DamBaoKetNoi(root);
                                if (loiMang != null)
                                {
                                    AppLog.Add(LogType.Warning, LogModule.UI, "Bỏ qua dọn theo ngày thư mục mạng, không kết nối được: " + loiMang, data: new { root });
                                    continue;
                                }
                                foreach (string imageFolder in DiskCleanup.FindExpiredDayFolders(root, deleteTo))
                                {
                                    AppState.recycleController.AddFolder(imageFolder);
                                    AppLog.Add(LogType.Info, LogModule.UI, "Xoa du lieu tu dong theo thoi gian", data: new { imageFolder = imageFolder });
                                    ActivityLog.Record("data", "data.auto_delete", "Xóa dữ liệu tự động theo thời gian: " + imageFolder, target: imageFolder, detail: new { mode = "by_days", days = AppState.configs.soNgayTuDongXoaDuLieu });
                                }
                            }
                            catch (Exception ex)
                            {
                                // một ổ lỗi không được chặn việc dọn các ổ còn lại
                                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi xóa dữ liệu theo thời gian", ex, new { root });
                            }
                        }
                    }
                    //xoa tran du lieu theo dung luong
                    else if (AppState.configs.CheDoXoaDuLieu == 2)
                    {
                        try
                        {
                            // Có thư mục mạng thì không xóa theo dung lượng (DriveInfo không đọc được UNC);
                            // chỉ dọn thư mục local theo ngày để không bị kẹt ảnh.
                            if (StorageFolders.CoThuMucMang(StorageFolders.All()))
                            {
                                AppLog.Add(LogType.Warning, LogModule.UI, "Chặn xóa theo dung lượng vì có thư mục lưu qua mạng; dọn theo ngày thay thế.", data: new { days = AppState.configs.soNgayTuDongXoaDuLieu });
                                DateTime deleteTo = DateTime.Now.AddDays(-AppState.configs.soNgayTuDongXoaDuLieu);
                                foreach (string root in StorageFolders.All())
                                {
                                    if (StorageFolders.LaDuongDanMang(root)) continue;
                                    try
                                    {
                                        foreach (string imageFolder in DiskCleanup.FindExpiredDayFolders(root, deleteTo))
                                            AppState.recycleController.AddFolder(imageFolder);
                                    }
                                    catch (Exception ex)
                                    {
                                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi dọn theo ngày thay thế cho thư mục local", ex, new { root });
                                    }
                                }
                            }
                            else
                                DiskCleanup.DeleteOldestOnFullDrives(AppState.configs.dungLuongXoaTran);
                        }
                        catch (Exception ex)
                        {
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong TuDongXoaDuLieuWorker_DoWork", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi TuDongXoaDuLieu", ex);
            }
        }
        #endregion

        #region background worker reload database
        DateTime thoiGianAutoUpdate = DateTime.Now;
        DateTime thoiGianAutoUpdateCamera = DateTime.Now;
        bool isResetThongTin = false;
        bool isResetThongTinCamera = false;
        string trangthaiES_Server = "...";
        private void backgroundWorkerReloadDatabase_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorkerReloadDatabase.CancellationPending)
            {
                try
                {
                    //kiểm tra biến update
                    DataTable dt = AppState.Database.Try(() => AppState.configs.Repo.Options.GetUpdateTimes(), (DataTable)null);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dtr = dt.Rows[0];
                        DateTime thoiGianUpdate = Convert.ToDateTime(dtr["updated_at"].ToString());
                        DateTime thoiGianUpdateCamera = Convert.ToDateTime(dtr["camera_updated_at"].ToString());

                        if (thoiGianAutoUpdate != thoiGianUpdate)
                        {
                            if (thoiGianUpdate >= DateTime.Now.AddMinutes(-1))
                            {
                                AppLog.Add(LogType.Info, LogModule.UI, "Cap nhat thong tin", data: new { productName = Application.ProductName, now = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                                ////update
                                thoiGianAutoUpdate = thoiGianUpdate;
                                isResetThongTin = true;
                            }
                        }

                        if (thoiGianAutoUpdateCamera != thoiGianUpdateCamera)
                        {
                            if (thoiGianUpdateCamera >= DateTime.Now.AddMinutes(-1))
                            {
                                AppLog.Add(LogType.Info, LogModule.UI, "Cap nhat thong tin CAM", data: new { productName = Application.ProductName, now = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                                ////update
                                thoiGianAutoUpdateCamera = thoiGianUpdateCamera;
                                isResetThongTinCamera = true;
                            }
                        }
                    }

                    trangthaiES_Server = ElasticWindowsService.EnsureElasticsearchRunning();
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong backgroundWorkerReloadDatabase_DoWork", ex);
                }
            }
        }
        #endregion

        #endregion

        #region timer synchronyze date time from server
        private void ServerTime_Tick(object sender, EventArgs e)
        {
            AppState.configs.ServerTimeNow.AddSeconds(1);
            tsDateTime.Text = AppState.configs.ServerTimeNow.ToString("dd/MM/yyyy HH:mm:ss");
            AppState.configs.ServerTimeNow = AppState.configs.ServerTimeNow.AddSeconds(1);

            // 30 phút đồng bộ 1 lần
            DateTime now = DateTime.Now;
            if (now.ToString("ss") == "00")
            {
                int minute = Convert.ToInt32(now.ToString("mm"));
                if (minute % 30 == 0)
                    AppState.configs.ServerTimeNow = DateTime.Now;
            }

            #region kiểm tra loại bỏ các object Cảnh báo đã xử lý

            if (AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN > 0)
            {
                switch (AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN)
                {
                    case 1://khuon mat
                        if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMatCanhBao")
                        {
                            foreach (Control control in flpDSTrungKhop.Controls)
                            {
                                if (control is ucFaceTCB)
                                {
                                    if (((ucFaceTCB)control).ObjectKM.IdEvent == AppState.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        else if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                        {
                            foreach (Control control in flpDSKhuonMat.Controls)
                            {
                                if (control is ucFaceTCB_CXD)
                                {
                                    if (((ucFaceTCB_CXD)control).ObjectKM.IdEvent == AppState.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                }

                AppState.configs.thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
            }
            #endregion
        }
        #endregion

        #region database reconnect worker

        #region databaseWorker_DoWork
        private void databaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    //timer 6 giây sẽ chạy worker
                    CheckConnectionToMainDatabase();

                    //xóa file không có dữ liệu nhận dạng
                    STM_AnNinh.Cameras.ucCamera[] dangChay = ucCameras;
                    for (int i = 0; i < dangChay.Length; i++)
                    {
                        STM_AnNinh.Cameras.ucCamera uc = dangChay[i];
                        if (uc != null && uc.listFileChoXoas.Count > 10)
                            uc.DonFileChoXoa(10);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong databaseWorker_DoWork", ex);
            }
        }
        #endregion

        #region check connection to main database
        int countSoLanLoiKetNoi = 0;
        private void CheckConnectionToMainDatabase()
        {
            try
            {
                if (!AppState.Database.IsConnected())
                {
                    countSoLanLoiKetNoi++;
                    if (countSoLanLoiKetNoi >= 5)
                        Application.Restart();

                    SetStatusStripMainDatabase(Color.Red);
                    // kết nối lại
                    AppState.Database.CheckConnection();
                    AppLog.Add(LogType.Info, LogModule.UI, "reconnect to main database");
                }
                else
                {
                    countSoLanLoiKetNoi = 0;
                    SetStatusStripMainDatabase(Color.Green);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong CheckConnectionToMainDatabase", ex);
            }
        }
        #endregion

        #region theardSafe for StatusStrip
        // forecolor
        delegate void SetStatusColorCallback(Color color);
        private void SetStatusStripMainDatabase(Color color)
        {
            if (statusStrip1.InvokeRequired)
            {
                SetStatusColorCallback d = new SetStatusColorCallback(SetStatusStripMainDatabase);
                this.Invoke(d, new object[] { color });
            }
            else
            {
                tsMainDatabaseStatus.BackColor = color;
            }
        }
        #endregion

        #endregion
    }
}
