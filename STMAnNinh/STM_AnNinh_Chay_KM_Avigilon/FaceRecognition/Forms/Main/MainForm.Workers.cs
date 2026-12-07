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
using STM_AnNinh.Controls;
using STM_AnNinh.Core;
using STM_AnNinh.Models;
using STM_AnNinh.Models.KetQua;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        #region timer status
        // timer show app status
        int countUpdate = 0;
        int countDongCanhBao = 0;
        bool isKhoiDongLaiMayLuc0Gio = false;

        bool isHienThiAnh = false;

        private DateTime lastTimeCheckStatus = DateTime.Now;

        private DateTime lastTimeRecycleImageFolder = DateTime.UtcNow;
        private DateTime lastTimeCheckAIServer = DateTime.UtcNow;
        int count_HienThongTin = 0;
        int count_HienDanhSachKhuonMat = 0;

        private async void timerStatus_Tick(object sender, EventArgs e)
        {
            try
            {
                if (DungChung.configs.isKichHienThongTinBS)
                    count_HienThongTin++;
                if (count_HienThongTin >= 5)
                {
                    count_HienThongTin = 0;
                    DungChung.configs.isKichHienThongTinBS = false;
                }

                if (DungChung.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao)
                    count_HienDanhSachKhuonMat++;
                if (count_HienDanhSachKhuonMat >= 60)
                {
                    count_HienDanhSachKhuonMat = 0;
                    DungChung.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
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
                        DungChung.configs.CreateImageFolder_DKXeThang();
                        lastTimeCheckStatus = DateTime.Now;
                    }
                    #endregion

                    #region check database connection + xóa file
                    databaseReconnectIndex++;
                    if (databaseReconnectIndex >= 6)
                    {
                        tsCountFileChoXoa.Text = "Delete: " + DungChung.recycleController.FileToDeleteCount + "/" + DungChung.recycleController.FolderToDeleteCount + "; " +
                            "Faces: " + DungChung.configs.nhanViens.Count.ToString() + ", " +
                            "License plates: " + DungChung.configs.vehicles.Count.ToString();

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
                    if (countDongCanhBao >= 3 && (DungChung.configs.MaDuyNhat_DongCanhBao != "" || DungChung.configs.IDEvent_DongCanhBao > -1))
                    {
                        countDongCanhBao = 0;
                        try
                        {
                            if (DungChung.configs.MaDuyNhat_DongCanhBao != "")
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    if (faceKMControl != null && faceKMControl.MaUID == DungChung.configs.MaDuyNhat_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
                                        DungChung.configs.MaDuyNhat_DongCanhBao = "";
                                        DungChung.configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    if (faceKMControl != null && faceKMControl.ObjectKM.IdEvent == DungChung.configs.IDEvent_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
                                        DungChung.configs.MaDuyNhat_DongCanhBao = "";
                                        DungChung.configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }

                    {
                        DateTime dt = DungChung.configs.GetDateTimeFromServer();
                        if (dt.Hour == 0 && dt.Minute == 0 && dt.Second <= 3)
                        {
                        }
                        else if (dt.Hour == 12 && dt.Minute == 0 && dt.Second <= 3)
                        {
                            Task.Run(() => DungChung.configs.taoBangLuuDuLieu());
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

                    if (DungChung.configs.thoigianTamHoanXuLy > DateTime.Now)
                    {
                        // stop all lane
                        StopCamera();
                        DungChung.configs.thoigianTamHoanXuLy = DateTime.Now.AddMinutes(-1);
                        Thread.Sleep(5000);
                        StartCamera();
                    }

                    #region isResetThongTin || isResetThongTinCamera
                    if (isResetThongTin || isResetThongTinCamera)
                    {
                        #region stop cac timer
                        // stop update status
                        timerStatus.Stop();

                        #endregion

                        #region load lai thong tin va chay lại phan mem tu dau
                        // start timer for update status
                        timerStatus.Start();
                        // start timer for synchronize datetime
                        ServerTime.Start();
                        DungChung.configs.LayThongTinKhaiBao();
                        DungChung.configs.LoadAppSettingFile();
                        DungChung.configs.LoadCameraConfigFile();

                        DungChung.configs.ptdt_a = (double)(DungChung.configs.nguongScoreCaoNhat * 100 - DungChung.configs.nguongScoreThapNhat * 100) / (100 - 50);
                        DungChung.configs.ptdt_b = (double)(DungChung.configs.nguongScoreThapNhat * 100 - DungChung.configs.ptdt_a * 50);

                        DungChung.configs.diemDoiChieuGH = (DungChung.configs.nguongChonTrackbarDoiChieu * DungChung.configs.ptdt_a + DungChung.configs.ptdt_b) * 0.01;

                        if (DungChung.configs.nguongChonTrackbarDoiChieu2 > 0)
                        {
                            DungChung.configs.diemDoiChieuGH2 = (DungChung.configs.nguongChonTrackbarDoiChieu2 * DungChung.configs.ptdt_a + DungChung.configs.ptdt_b) * 0.01;
                        }

                        chkGomNhomGiong.Checked = DungChung.configs.isGomNhomDoiChieuGiong;
                        chkGomNhomKhac.Checked = DungChung.configs.isGomNhomDoiChieuKhac;

                        Task.Run(() => DungChung.configs.DeleteSnapshotTempFiles());
                        DatLaiLayoutGiaoDien();
                        #endregion
                        isResetThongTin = false;
                        isResetThongTinCamera = false;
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
                Configuration.logger.Error(ex.ToString());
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

                DungChung.configs.LogError("StartWebClient error: " + objException.ToString());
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
                    string imageFolderOriginal = Configuration.imageFolder;
                    //xoa du lieu theo ngay
                    if (DungChung.configs.CheDoXoaDuLieu == 1)
                    {
                        DateTime deleteTo = DateTime.Now.AddDays(-DungChung.configs.soNgayTuDongXoaDuLieu);

                        for (int i = 0; i < 5; i++)
                        {
                            DateTime datetimeDel = deleteTo.AddDays(-i);
                            string imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                            if (System.IO.Directory.Exists(imageFolder))
                            {
                                DungChung.recycleController.AddFolder(imageFolder);
                                Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            }
                        }
                    }
                    //xoa tran du lieu theo dung luong
                    else if (DungChung.configs.CheDoXoaDuLieu == 2)
                    {
                        try
                        {
                            string tenOCung = imageFolderOriginal.Substring(0, 1).ToUpper();

                            double freespace = 0;
                            if (DungChung.configs.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                            {
                                if (freespace <= DungChung.configs.dungLuongXoaTran)
                                {
                                    DungChung.configs.xoaFileTheoDungLuong(false);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("TuDongXoaDuLieu:" + ex.ToString());
            }
        }
        #endregion

        #region background worker reload database
        DateTime thoiGianAutoUpdate = DungChung.configs.GetDateTimeFromServer();
        DateTime thoiGianAutoUpdateCamera = DungChung.configs.GetDateTimeFromServer();
        bool isResetThongTin = false;
        bool isResetThongTinCamera = false;
        string trangthaiES_Server = "...";
        private async void backgroundWorkerReloadDatabase_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorkerReloadDatabase.CancellationPending)
            {
                try
                {
                    //kiểm tra biến update
                    DataTable dt = DungChung.configs.Try(() => DungChung.configs.Repo.Options.GetUpdateTimes(), (DataTable)null);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dtr = dt.Rows[0];
                        DateTime thoiGianUpdate = Convert.ToDateTime(dtr["updated_at"].ToString());
                        DateTime thoiGianUpdateCamera = Convert.ToDateTime(dtr["camera_updated_at"].ToString());

                        if (thoiGianAutoUpdate != thoiGianUpdate)
                        {
                            if (thoiGianUpdate >= DungChung.configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                ////update
                                thoiGianAutoUpdate = thoiGianUpdate;
                                isResetThongTin = true;
                            }
                        }

                        if (thoiGianAutoUpdateCamera != thoiGianUpdateCamera)
                        {
                            if (thoiGianUpdateCamera >= DungChung.configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin CAM " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                ////update
                                thoiGianAutoUpdateCamera = thoiGianUpdateCamera;
                                isResetThongTinCamera = true;
                            }
                        }
                    }

                    trangthaiES_Server = DungChung.configs.GetStatus_Elasticsearch_service();
                    if (trangthaiES_Server != "Running")
                    {
                        await DungChung.configs.Start_Elasticsearch_service_asynAsync();
                        trangthaiES_Server = DungChung.configs.GetStatus_Elasticsearch_service();
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }
        #endregion

        #endregion

        #region timer synchronyze date time from server
        private void ServerTime_Tick(object sender, EventArgs e)
        {
            DungChung.configs.ServerTimeNow.AddSeconds(1);
            tsDateTime.Text = DungChung.configs.ServerTimeNow.ToString("dd/MM/yyyy HH:mm:ss");
            DungChung.configs.ServerTimeNow = DungChung.configs.ServerTimeNow.AddSeconds(1);

            // 30 phút đồng bộ 1 lần
            DateTime now = DateTime.Now;
            if (now.ToString("ss") == "00")
            {
                int minute = Convert.ToInt32(now.ToString("mm"));
                if (minute % 30 == 0)
                    DungChung.configs.ServerTimeNow = DungChung.configs.GetDateTimeFromServer();
            }

            #region kiểm tra loại bỏ các object Cảnh báo đã xử lý

            if (DungChung.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN > 0)
            {
                switch (DungChung.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN)
                {
                    case 1://khuon mat
                        if (DungChung.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMatCanhBao")
                        {
                            foreach (Control control in flpDSTrungKhop.Controls)
                            {
                                if (control is ucFaceTCB)
                                {
                                    if (((ucFaceTCB)control).ObjectKM.IdEvent == DungChung.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        else if (DungChung.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                        {
                            foreach (Control control in flpDSKhuonMat.Controls)
                            {
                                if (control is ucFaceTCB_CXD)
                                {
                                    if (((ucFaceTCB_CXD)control).ObjectKM.IdEvent == DungChung.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                }

                DungChung.configs.thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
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
                    for (int i = 0; i < 10; i++)
                    {
                        if (DungChung.configs.cameras[i].Enable)
                        {
                            HashSet<FileChoXoa> hashFileDaXuLys = new HashSet<FileChoXoa>();

                            if (ucCameras[i].listFileChoXoas.Count() > 10)
                            {
                                foreach (FileChoXoa fileChoXoa in ucCameras[i].listFileChoXoas.Keys)
                                {
                                    if (fileChoXoa.ngaygio.AddSeconds(10) <= DateTime.Now)
                                    {
                                        string fileAnh = fileChoXoa.fileanh;
                                        string fileAnhTC = fileChoXoa.fileanhTC;
                                        bool isXoaFile = true;
                                        if (ucCameras[i].listFileCoDuLieu_KMs.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_KMs.TryRemove(fileAnh, out temp);

                                            isXoaFile = false;
                                        }
                                        if (ucCameras[i].listFileCoDuLieu_BSs.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_BSs.TryRemove(fileAnh, out temp);

                                            isXoaFile = false;
                                        }
                                        if (ucCameras[i].listFileCoDuLieu_DamDongs.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_DamDongs.TryRemove(fileAnh, out temp);
                                            isXoaFile = false;
                                        }
                                        if (ucCameras[i].listFileCoDuLieu_VungCams.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_VungCams.TryRemove(fileAnh, out temp);
                                            isXoaFile = false;
                                        }
                                        if (ucCameras[i].listFileCoDuLieu_DanhNhaus.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_DanhNhaus.TryRemove(fileAnh, out temp);
                                            isXoaFile = false;
                                        }
                                        if (ucCameras[i].listFileCoDuLieu_Ngas.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_Ngas.TryRemove(fileAnh, out temp);
                                            isXoaFile = false;
                                        }
                                        if (ucCameras[i].listFileCoDuLieu_RoiDis.ContainsKey(fileAnh))
                                        {
                                            string temp = "";
                                            ucCameras[i].listFileCoDuLieu_RoiDis.TryRemove(fileAnh, out temp);
                                            isXoaFile = false;
                                        }
                                        if (isXoaFile)
                                        {
                                            DungChung.recycleController.AddFile(fileAnh);
                                            if (fileAnhTC.Length > 0)
                                            {
                                                DungChung.recycleController.AddFile(fileAnhTC);
                                            }
                                        }

                                        hashFileDaXuLys.Add(fileChoXoa);
                                    }
                                }
                            }

                            if (hashFileDaXuLys.Count > 0)
                            {
                                foreach (FileChoXoa fileChoXoa in hashFileDaXuLys)
                                {
                                    DateTime outDT = DateTime.Now;
                                    ucCameras[i].listFileChoXoas.TryRemove(fileChoXoa, out outDT);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        #region check connection to main database
        int countSoLanLoiKetNoi = 0;
        private void CheckConnectionToMainDatabase()
        {
            try
            {
                if (!DungChung.configs.IsMainDatabaseConnected())
                {
                    countSoLanLoiKetNoi++;
                    if (countSoLanLoiKetNoi >= 5)
                        Application.Restart();

                    SetStatusStripMainDatabase(Color.Red);
                    // kết nối lại
                    DungChung.configs.OpenMainDatabaseConnection();
                    Configuration.logger.Information("reconnect to main database");
                }
                else
                {
                    countSoLanLoiKetNoi = 0;
                    SetStatusStripMainDatabase(Color.Green);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
