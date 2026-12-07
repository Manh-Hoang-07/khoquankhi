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
                if (configs.isKichHienThongTinBS)
                    count_HienThongTin++;
                if (count_HienThongTin >= 5)
                {
                    count_HienThongTin = 0;
                    configs.isKichHienThongTinBS = false;
                }

                if (configs.isTamDungXuLyDoMoDSKhuonMatCanhBao)
                    count_HienDanhSachKhuonMat++;
                if (count_HienDanhSachKhuonMat >= 60)
                {
                    count_HienDanhSachKhuonMat = 0;
                    configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
                }

                if (StaticPool.isRestartAppByError)
                {
                    MainForm_FormClosing(null, null);
                    //Application.Exit();
                }
                else
                {
                    isHienThiAnh = chkHienThiAnh.Checked;

                    #region tao thu muc anh đăng ký để các phần mềm client đăng ký được ảnh khuôn mặt
                    if (lastTimeCheckStatus.Date != DateTime.Now.Date)
                    {
                        //if (configs.ipMayTinh == "10.82.160.131")
                        configs.CreateImageFolder_DKXeThang();
                        lastTimeCheckStatus = DateTime.Now;
                    }
                    #endregion

                    #region check database connection + xóa file
                    databaseReconnectIndex++;
                    if (databaseReconnectIndex >= 6)
                    {
                        //tsCountFileChoXoa.Text = "File: " + listFileChoXoas.Length.ToString() + "; " +
                        //    "DS đối tượng KM: " + configs.nhanViens.Count.ToString() + ", " +
                        //    "BS: " + configs.vehicles.Count.ToString();

                        tsCountFileChoXoa.Text = "Delete: " + recycleController.FileToDeleteCount + "/" + recycleController.FolderToDeleteCount + "; " +
                            "Faces: " + configs.nhanViens.Count.ToString() + ", " +
                            "License plates: " + configs.vehicles.Count.ToString();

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
                    if (countDongCanhBao >= 3 && (configs.MaDuyNhat_DongCanhBao != "" || configs.IDEvent_DongCanhBao > -1))
                    {
                        countDongCanhBao = 0;
                        try
                        {
                            if (configs.MaDuyNhat_DongCanhBao != "")
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    //MessageBox.Show(faceKMControl.MaDuyNhat + "  " + configs.MaDuyNhat_DongCanhBao);
                                    if (faceKMControl != null && faceKMControl.MaUID == configs.MaDuyNhat_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
                                        configs.MaDuyNhat_DongCanhBao = "";
                                        configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    //MessageBox.Show(faceKMControl.MaDuyNhat + "  " + configs.MaDuyNhat_DongCanhBao);
                                    if (faceKMControl != null && faceKMControl.ObjectKM.IdEvent == configs.IDEvent_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
                                        configs.MaDuyNhat_DongCanhBao = "";
                                        configs.IDEvent_DongCanhBao = -1;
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

                    //if (configs.isKhoiDongLaiPMLuc0Gio)
                    {
                        DateTime dt = configs.GetDateTimeFromServer();
                        if (dt.Hour == 0 && dt.Minute == 0 && dt.Second <= 3)
                        {
                            //Configuration.logger.Information("Khoi dong lai may tinh luc 0 gio");
                            //isKhoiDongLaiMayLuc0Gio = true;
                            //Application.Restart();
                        }
                        else if (dt.Hour == 12 && dt.Minute == 0 && dt.Second <= 3)
                        {
                            Task.Run(() => configs.taoBangLuuDuLieu());
                        }
                    }
                    #endregion

                    #region xoa du lieu tu dong tu 22 den 23 gio
                    //if (DateTime.Now.Hour == 22 && DateTime.Now.Minute < 30 && recycleController.FolderToDeleteCount <= 0)
                    if (DateTime.UtcNow.Subtract(lastTimeRecycleImageFolder).TotalMinutes > 30)
                    {
                        if (!TuDongXoaDuLieuWorker.IsBusy)
                        {
                            lastTimeRecycleImageFolder = DateTime.UtcNow;
                            TuDongXoaDuLieuWorker.RunWorkerAsync();
                        }
                    }
                    #endregion

                    if (configs.thoigianTamHoanXuLy > DateTime.Now)
                    {
                        // stop all lane
                        StopCamera();
                        configs.thoigianTamHoanXuLy = DateTime.Now.AddMinutes(-1);
                        Thread.Sleep(5000);
                        StartCamera();
                    }

                    #region isResetThongTin || isResetThongTinCamera
                    if (isResetThongTin || isResetThongTinCamera)
                    {
                        #region stop cac timer
                        // stop update status
                        timerStatus.Stop();

                        //if (isResetThongTinCamera)
                        //{
                        //    // stop all lane
                        //    StopCamera();
                        //}
                        #endregion

                        #region load lai thong tin va chay lại phan mem tu dau
                        // start timer for update status
                        timerStatus.Start();
                        // start timer for synchronize datetime
                        ServerTime.Start();
                        configs.LayThongTinKhaiBao();
                        configs.LoadAppSettingFile();
                        configs.LoadCameraConfigFile();

                        //if (isResetThongTinCamera)
                        //{
                        //    StartCamera();
                        //}

                        configs.ptdt_a = (double)(configs.nguongScoreCaoNhat * 100 - configs.nguongScoreThapNhat * 100) / (100 - 50);
                        configs.ptdt_b = (double)(configs.nguongScoreThapNhat * 100 - configs.ptdt_a * 50);

                        configs.diemDoiChieuGH = (configs.nguongChonTrackbarDoiChieu * configs.ptdt_a + configs.ptdt_b) * 0.01;

                        if (configs.nguongChonTrackbarDoiChieu2 > 0)
                        {
                            configs.diemDoiChieuGH2 = (configs.nguongChonTrackbarDoiChieu2 * configs.ptdt_a + configs.ptdt_b) * 0.01;
                        }

                        chkGomNhomGiong.Checked = configs.isGomNhomDoiChieuGiong;
                        chkGomNhomKhac.Checked = configs.isGomNhomDoiChieuKhac;

                        Task.Run(() => configs.DeleteSnapshotTempFiles());
                        DatLaiLayoutGiaoDien();
                        #endregion
                        isResetThongTin = false;
                        isResetThongTinCamera = false;
                    }
                    #endregion

                    #region check ai server status
                    //if (DateTime.UtcNow.Subtract(lastTimeCheckAIServer).TotalSeconds > 120.0)
                    //{
                    //    lastTimeCheckAIServer = DateTime.UtcNow;

                    //    if (configs.isCoKM && !(await aiFaceServer.IsRunning()))
                    //    {   
                    //        tsFaceServer.ForeColor = Color.Red;
                    //    }
                    //    else
                    //    {
                    //        tsFaceServer.ForeColor = Color.Green;
                    //    }

                    //    if (configs.isCoBS && !(await aiBienSoServer.IsRunning()))
                    //    {
                    //        tsANPRServer.ForeColor = Color.Red;
                    //    }
                    //    else
                    //    {
                    //        tsANPRServer.ForeColor = Color.Green;
                    //    }

                    //    if (configs.isCoDD && !(await aiHeadServer.IsRunning()))
                    //    {
                    //        tsHeadServer.ForeColor = Color.Red;
                    //    }
                    //    else
                    //    {
                    //        tsHeadServer.ForeColor = Color.Green;
                    //    }

                    //    //if (!IsRunningkNodeJS())
                    //    //{
                    //    //    tsNodeServer.ForeColor = Color.Red;
                    //    //    callVBScipt(Application.StartupPath + @"\STM_AnNinh_NodeJS", "launchquie.vbs");
                    //    //}
                    //    //else
                    //    //{
                    //    //    tsNodeServer.ForeColor = Color.Green;
                    //    //}
                    //}
                    #endregion


                    //tsANPRServer.Text = "ANPR server: " + numOfANPRTask;
                    //tsFaceServer.Text = "Face server: " + numOfFaceTask;
                    //tsHeadServer.Text = "Human server: " + numOfHeadTask;
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        //public bool IsRunningkNodeJS()
        //{
        //    bool ret = false;

        //    try
        //    {
        //        string requestUrl = "http://" + imageServerIP + ":" + 5000;
        //        var client = new RestSharp.RestClient(requestUrl);
        //        client.Timeout = 5000;
        //        var request = new RestSharp.RestRequest
        //        {
        //            Resource = "/",
        //            Method = RestSharp.Method.GET
        //        };

        //        var response = client.Execute(request);
        //        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        //        {
        //            if (!string.IsNullOrEmpty(response.Content))
        //                ret = response.Content == "STM_AnNinh !!!!";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MainForm.configs.LogError(ex);
        //    }

        //    return ret;
        //}



        private void tsFaceServer_Click(object sender, EventArgs e)
        {
            //DialogResult resultButton = MessageBox.Show("Bật AI Khuôn mặt ... ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (resultButton == DialogResult.Yes)
            //{
            //    aiFaceServer.ServerIP = configs.apiFaceIP;
            //    aiFaceServer.ServerPort = configs.apiFacePort;
            //    aiFaceServer.APIKey = configs.apiFaceKey;

            //    if (!string.IsNullOrEmpty(configs.apiFacePath) && (configs.apiFaceIP == "127.0.0.1" || configs.apiFaceIP.ToLower() == "localhost"))
            //    {
            //        aiFaceServer.Start(configs.apiFacePath);
            //    }

            //}
        }

        private void tsANPRServer_Click(object sender, EventArgs e)
        {
            //DialogResult resultButton = MessageBox.Show("Bật AI Biển số ... ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (resultButton == DialogResult.Yes)
            //{
            //    aiBienSoServer.ServerIP = configs.apiBienSoIP;
            //    aiBienSoServer.ServerPort = configs.apiBienSoPort;
            //    aiBienSoServer.APIKey = configs.apiBienSoKey;

            //    if (!string.IsNullOrEmpty(configs.apiBienSoPath) && (configs.apiBienSoIP == "127.0.0.1" || configs.apiBienSoIP.ToLower() == "localhost"))
            //    {
            //        aiBienSoServer.Start(configs.apiBienSoPath);
            //    }
            //}

        }

        private void tsHeadServer_Click(object sender, EventArgs e)
        {
            //DialogResult resultButton = MessageBox.Show("Bật AI Đám đông & Vùng cấm ... ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (resultButton == DialogResult.Yes)
            //{
            //    aiHeadServer.ServerIP = configs.apiHeadIP;
            //    aiHeadServer.ServerPort = configs.apiHeadPort;
            //    aiHeadServer.APIKey = configs.apiHeadKey;

            //    if (!string.IsNullOrEmpty(configs.apiHeadPath) && (configs.apiHeadIP == "127.0.0.1" || configs.apiHeadIP.ToLower() == "localhost"))
            //    {
            //        aiHeadServer.Start(configs.apiHeadPath);
            //    }
            //}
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
                    //System.Diagnostics.Process proc = new System.Diagnostics.Process();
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

                MainForm.configs.LogError("StartWebClient error: " + objException.ToString());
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
                    if (configs.CheDoXoaDuLieu == 1)
                    {
                        DateTime deleteTo = DateTime.Now.AddDays(-configs.soNgayTuDongXoaDuLieu);

                        for (int i = 0; i < 5; i++)
                        {
                            DateTime datetimeDel = deleteTo.AddDays(-i);
                            string imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                            //imagePathDel.Enqueue(imageFolder);
                            if (System.IO.Directory.Exists(imageFolder))
                            {
                                recycleController.AddFolder(imageFolder);
                                Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            }
                        }
                    }
                    //xoa tran du lieu theo dung luong
                    else if (configs.CheDoXoaDuLieu == 2)
                    {
                        try
                        {
                            string tenOCung = imageFolderOriginal.Substring(0, 1).ToUpper();

                            double freespace = 0;
                            if (configs.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                            {
                                if (freespace <= configs.dungLuongXoaTran)
                                {
                                    configs.xoaFileTheoDungLuong(false);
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
        DateTime thoiGianAutoUpdate = configs.GetDateTimeFromServer();
        DateTime thoiGianAutoUpdateCamera = configs.GetDateTimeFromServer();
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
                    DataTable dt = configs.Try(() => configs.Repo.Options.GetUpdateTimes(), (DataTable)null);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dtr = dt.Rows[0];
                        DateTime thoiGianUpdate = Convert.ToDateTime(dtr["updated_at"].ToString());
                        DateTime thoiGianUpdateCamera = Convert.ToDateTime(dtr["camera_updated_at"].ToString());

                        if (thoiGianAutoUpdate != thoiGianUpdate)
                        {
                            if (thoiGianUpdate >= configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                ////update
                                //configs.LayThongTinKhaiBao();
                                thoiGianAutoUpdate = thoiGianUpdate;
                                isResetThongTin = true;
                            }
                        }

                        if (thoiGianAutoUpdateCamera != thoiGianUpdateCamera)
                        {
                            if (thoiGianUpdateCamera >= configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin CAM " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                ////update
                                //configs.LayThongTinKhaiBao();
                                thoiGianAutoUpdateCamera = thoiGianUpdateCamera;
                                isResetThongTinCamera = true;
                            }
                        }

                    }

                    trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
                    if (trangthaiES_Server != "Running")
                    {
                        await MainForm.configs.Start_Elasticsearch_service_asynAsync();
                        trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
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

            configs.ServerTimeNow.AddSeconds(1);
            tsDateTime.Text = configs.ServerTimeNow.ToString("dd/MM/yyyy HH:mm:ss");
            configs.ServerTimeNow = configs.ServerTimeNow.AddSeconds(1);

            // 30 phút đồng bộ 1 lần
            DateTime now = DateTime.Now;
            if (now.ToString("ss") == "00")
            {
                int minute = Convert.ToInt32(now.ToString("mm"));
                if (minute % 30 == 0)
                    configs.ServerTimeNow = configs.GetDateTimeFromServer();
            }

            #region kiểm tra loại bỏ các object Cảnh báo đã xử lý

            if (MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN > 0)
            {
                switch (MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN)
                {
                    case 1://khuon mat
                        if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMatCanhBao")
                        {
                            foreach (Control control in flpDSTrungKhop.Controls)
                            {
                                if (control is ucFaceTCB)
                                {
                                    if (((ucFaceTCB)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        else if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                        {
                            foreach (Control control in flpDSKhuonMat.Controls)
                            {
                                if (control is ucFaceTCB_CXD)
                                {
                                    if (((ucFaceTCB_CXD)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                }

                MainForm.configs.thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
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
                        if (configs.cameras[i].Enable)
                        {
                            HashSet<FileChoXoa> hashFileDaXuLys = new HashSet<FileChoXoa>();
                            //Console.WriteLine("ucCameras[i].listFileChoXoas = " + ucCameras[i].listFileChoXoas.Count);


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
                                        //Console.WriteLine("fileToDelete = " + fileToDelete.Count);
                                        if (isXoaFile)
                                        {
                                            //fileToDelete.Enqueue(fileAnh);
                                            recycleController.AddFile(fileAnh);
                                            if (fileAnhTC.Length > 0)
                                            {
                                                recycleController.AddFile(fileAnhTC);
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
                if (!configs.IsMainDatabaseConnected())
                {
                    countSoLanLoiKetNoi++;
                    if (countSoLanLoiKetNoi >= 5)
                        Application.Restart();

                    SetStatusStripMainDatabase(Color.Red);
                    // kết nối lại
                    configs.OpenMainDatabaseConnection();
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
