using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using AForge.Vision.Motion;
using CefSharp.DevTools.SystemInfo;
using ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using Newtonsoft.Json;
using RestSharp;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;

namespace STM_AnNinh
{
    public delegate void NhanDangBSCompleteEventHandler(object sender, List<KetQuaObjectAI> listKQBienSos);
    public delegate void NhanDangKMCompleteEventHandler(object sender, List<KetQuaObjectAI> listKQKhuonMats);
    public delegate void NhanDangDamDongCompleteEventHandler(object sender, KetQuaObjectAI kqDamDong);
    public delegate void NhanDangVungCamCompleteEventHandler(object sender, KetQuaObjectAI kqVungCam);
    public delegate void NhanDangDanhNhauCompleteEventHandler(object sender, KetQuaObjectAI kqDanhNhau);
    public delegate void NhanDangKhoiChayCompleteEventHandler(object sender, KetQuaObjectAI kqKhoiChay);
    public delegate void NhanDangKhauTrangKinhRamCompleteEventHandler(object sender, KetQuaObjectAI kqAnNinh);
    public delegate void NhanDangNgaCompleteEventHandler(object sender, KetQuaObjectAI kqNga);
    public delegate void NhanDangRoiDiCompleteEventHandler(object sender, KetQuaObjectAI kqRoiDi);
    public partial class ucCamera : UserControl
    {
        private delegate void BitmapDelegate(Bitmap theBitmap);
        private delegate void VoidDelegate();

        private bool prepareToStop = false;

        private System.Timers.Timer saveESTimer = new System.Timers.Timer();
        private System.Windows.Forms.Timer autoCaptureTimer = new System.Windows.Forms.Timer();

        private string selected_ai = "";
        private HieuUngAI hieuUngAIs = new HieuUngAI();

        /// <summary>Đọc cấu hình AI từ JSON; GPS rỗng/null/sai định dạng thì trả về cấu hình mặc định (không bao giờ null).</summary>
        private static HieuUngAI DocHieuUngAI(string json)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(json))
                {
                    HieuUngAI kq = JsonConvert.DeserializeObject<HieuUngAI>(json);
                    if (kq != null) return kq;
                }
            }
            catch (JsonException)
            {
            }
            return new HieuUngAI();
        }

        private string tenCameras = "Chưa thiết lập";
        private DiemGS currentDiemGS = new DiemGS();

        public ConcurrentDictionary<FileChoXoa,DateTime> listFileChoXoas = new ConcurrentDictionary<FileChoXoa, DateTime>();

        //public HashSet<string> listFileCoDuLieu_KMs = new HashSet<string>();
        //public HashSet<string> listFileCoDuLieu_BSs = new HashSet<string>();
        //public HashSet<string> listFileCoDuLieu_DamDongs = new HashSet<string>();
        //public HashSet<string> listFileCoDuLieu_VungCams = new HashSet<string>();


        public ConcurrentDictionary<string, string> listFileCoDuLieu_KMs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_BSs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_DamDongs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_VungCams = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_DanhNhaus = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_Ngas = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_RoiDis = new ConcurrentDictionary<string, string>();

        public int indexCamera = -1;
        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set {  currentCamera = value; }
        }

        private int apiIndex = 0;
        public int APIIndex
        {
            set { apiIndex = value; }
        }

        public event NhanDangKMCompleteEventHandler NhanDangKMCompleteEvent;
        public event NhanDangKhauTrangKinhRamCompleteEventHandler NhanDangKhauTrangKinhCompleteEvent;
        public event NhanDangBSCompleteEventHandler NhanDangBSCompleteEvent;
        public event NhanDangDamDongCompleteEventHandler NhanDangDamDongCompleteEvent;
        public event NhanDangKhoiChayCompleteEventHandler NhanDangKhoiChayCompleteEvent;
        public event NhanDangVungCamCompleteEventHandler NhanDangVungCamCompleteEvent;
        public event NhanDangDanhNhauCompleteEventHandler NhanDangDanhNhauCompleteEvent;
        public event NhanDangNgaCompleteEventHandler NhanDangNgaCompleteEvent;
        public event NhanDangRoiDiCompleteEventHandler NhanDangRoiDiCompleteEvent;


        private MotionDetector detector1 = null;                                                    // motion detector (for analyze lane 1)
        private System.Windows.Forms.Timer laneAnalyzeTimer1 = new System.Windows.Forms.Timer();    // analyze lane 1
        private System.Windows.Forms.Timer alarmTimer1 = new System.Windows.Forms.Timer();          // counter used for flashing
        private int flash1 = 0;

        public ucCamera()
        {
            InitializeComponent();

            // saveESTimer timer
            saveESTimer.AutoReset = true;
            saveESTimer.Interval = 30; //mili second
            saveESTimer.Elapsed += new System.Timers.ElapsedEventHandler(SaveESTimer_Tick);
            GC.KeepAlive(saveESTimer);
        }

        #region start/stop camera
        /// <summary>Mô tả lỗi của lần Start() gần nhất, null nếu không có lỗi.</summary>
        public string LoiKhoiDong { get; private set; }
        private Label lblLoiKhoiDong;

        public static string MoTaLoiCamera(Exception ex)
        {
            var com = ex as System.Runtime.InteropServices.COMException;
            if (com != null && com.ErrorCode == unchecked((int)0x80040154)) // REGDB_E_CLASSNOTREG
                return "Máy chưa cài thư viện phát video (ActiveX) cho kiểu luồng này. Hãy chọn kiểu luồng khác hoặc cài SDK của camera.";
            return ex.Message;
        }

        private void HienThiLoiKhoiDong()
        {
            if (lblLoiKhoiDong != null)
            {
                panelCamera.Controls.Remove(lblLoiKhoiDong);
                lblLoiKhoiDong.Dispose();
                lblLoiKhoiDong = null;
            }
            if (LoiKhoiDong == null) return;

            lblLoiKhoiDong = new Label();
            lblLoiKhoiDong.Dock = DockStyle.Fill;
            lblLoiKhoiDong.TextAlign = ContentAlignment.MiddleCenter;
            lblLoiKhoiDong.BackColor = Color.Black;
            lblLoiKhoiDong.ForeColor = Color.OrangeRed;
            lblLoiKhoiDong.Text = "Không mở được camera\n" + LoiKhoiDong;
            panelCamera.Controls.Add(lblLoiKhoiDong);
            lblLoiKhoiDong.BringToFront();
        }

        public void Start()
        {
            LoiKhoiDong = null;
            HienThiLoiKhoiDong();
            try
            {
                if (currentCamera != null)
                {
                    prepareToStop = false;

                    // lấy các setting AI của camera
                    hieuUngAIs = DocHieuUngAI(currentCamera.GPS);

                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]";
                    if (hieuUngAIs.isNDKhuonMat)
                        MainForm.configs.isCoKM = true;
                    if (hieuUngAIs.isNDBienSo)
                        MainForm.configs.isCoBS = true;

                    // hiển thị vùng cấm
                    if (hieuUngAIs.isVungCam && StaticPool.isCoVungCam)
                    {
                        MainForm.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungCam;
                    }
                    else if (hieuUngAIs.isChay && StaticPool.isCoKhoiChay)
                    {
                        ///MainForm.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungChay;
                    }
                    else if (hieuUngAIs.isRoiDi && StaticPool.isCoNguoiRoiViTri)
                    {
                        ///MainForm.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyRoiDi;
                    }
                    else
                    {
                        currentCamera.MotionPolygonPoints = null;
                    }
                    // start camera
                    currentCamera.CameraError += new CameraErrorEventHandler(camera_CameraError);
                    //currentCamera.DisplayRate = 2;
                    currentCamera.ShowOverlayFrameRate = true;
                    // ô nhỏ ở danh sách: vẽ nhanh (nội suy thấp), chỉ ảnh hưởng hình hiển thị, không ảnh hưởng ảnh chụp cho AI
                    currentCamera.FastRendering = true;


                    if (currentCamera.LaneLocation != "")
                        tenCameras = currentCamera.LaneLocation;

                    // lay cac thong tin ve diem giam sat
                    // camera chưa gán điểm giám sát -> GetDiemGiamSatByTenDiemGS trả null, các chỗ dùng currentDiemGS.* sẽ lỗi và bị nuốt (không hiện cảnh báo)
                    currentDiemGS = MainForm.configs.diemGSs.GetDiemGiamSatByTenDiemGS(tenCameras) ?? new DiemGS();

                    {
                        KhoiDongCamera.Chay(currentCamera);
                        //if (currentCamera.TextOverlay != "")
                        //    tenCameras = currentCamera.TextOverlay;
                        if (currentCamera.videoSourcePlayer != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer).Name = "videoSourcePlayer";
                            ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                            ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);

                            if (currentCamera.DisplayStream == 2 && currentCamera.videoSourcePlayer2 != null)
                            {
                                ((Control)currentCamera.videoSourcePlayer2).Name = "videoSourcePlayer2";
                                ((Control)currentCamera.videoSourcePlayer2).Dock = DockStyle.Fill;
                                ((Control)currentCamera.videoSourcePlayer2).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);
                                panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer2);
                            }
                            else
                            {
                                panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer);
                                // ô nhỏ: thu nhỏ khung hình trên luồng giải mã, tránh GDI+ co ảnh 2K/4K trên luồng giao diện
                                VeNhanhOCamera.Gan(currentCamera.videoSourcePlayer, panelCamera);
                            }
                        }
                    }

                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]";

                    if (currentCamera.CaptureMode == 0)
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkGreen);
                    else if (currentCamera.CaptureMode == 1)
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkBlue);
                    else if (currentCamera.CaptureMode == 2)
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkOrange);
                    else
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.Red);

                    labelDetectionTime1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);
                    lblMotionLevel1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);

                    saveESTimer.Start();
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " start error: " + ex.ToString());
                LoiKhoiDong = MoTaLoiCamera(ex);
                HienThiLoiKhoiDong();
            }
        }

        private string get_selected_ai_description(HieuUngAI hieuUngAIs)
        {
            selected_ai = "";
            try
            {
                if (hieuUngAIs.isNDBienSo)
                    selected_ai += "BS(" + numOfANPRTask + "),";
                if (hieuUngAIs.isNDKhuonMat)
                    selected_ai += "KM(" + numOfFaceTask + "),";

                //if (MainForm.configs.thoigianStartPhanMem.AddMinutes(2) < DateTime.Now && MainForm.configs.gioiHanSoHangDoiGuiDenAi >= 4 && Math.Abs(numOfFaceTask) >= MainForm.configs.gioiHanSoHangDoiGuiDenAi)
                //{
                //    Configuration.logger.Information("Đóng phần mềm vì vượt quá giới hạn Ai " + numOfFaceTask + "/" + MainForm.configs.gioiHanSoHangDoiGuiDenAi);

                //    StaticPool.prepareToRestartOrShutdown = true;
                //    StaticPool.isRestartAppByError = true;

                //    //System.Windows.Forms.Application.Exit();
                //}

                if (hieuUngAIs.isDanhNhau)
                {
                    //StaticPool.isCoDanhNhau = true;
                    if (hieuUngAIs.isDamDong)
                    {
                        //StaticPool.isCoDamDong = true;

                        if (hieuUngAIs.isVungCam)
                        {
                            //StaticPool.isCoVungCam = true;
                            selected_ai += "ĐN,ĐĐ,VC(" + numOfHeadTask + "),";
                        }
                        else
                        {
                            selected_ai += "ĐN,ĐĐ(" + numOfHeadTask + "),";
                        }

                    }
                    if (hieuUngAIs.isVungCam)
                    {
                        //StaticPool.isCoVungCam = true;
                        selected_ai += "ĐN,VC(" + numOfHeadTask + "),";
                    }
                }
                else
                {
                    if (hieuUngAIs.isDamDong)
                    {
                        //StaticPool.isCoDamDong = true;

                        if (hieuUngAIs.isVungCam)
                        {
                            //StaticPool.isCoVungCam = true;
                            selected_ai += "ĐĐ,VC(" + numOfHeadTask + "),";
                        }
                        else
                        {
                            selected_ai += "ĐĐ(" + numOfHeadTask + "),";
                        }

                    }
                    if (hieuUngAIs.isVungCam)
                    {
                        //StaticPool.isCoVungCam = true;
                        selected_ai += "VC(" + numOfHeadTask + "),";
                    }
                }

                if (selected_ai.EndsWith(","))
                    selected_ai = selected_ai.Substring(0, selected_ai.Length - 1);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            return selected_ai;
        }

        public void SignalToStop() 
        {
            prepareToStop = true;
            try
            {
                if (currentCamera != null)
                {
                    KhoiDongCamera.ChuanBiNgat(currentCamera);
                    currentCamera.SignalToStop();
                }
            }
            catch (Exception ex)
            {
                // camera lỗi không được làm đứt chuỗi ngắt / lưu / chạy lại của bên gọi
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " signal to stop error: " + ex.ToString());
            }
        }

        public void Stop()
        {
            prepareToStop = true;

            try
            {
                prepareToStop = true;

                if (currentCamera != null)
                {
                    if (currentCamera.videoSourcePlayer != null)
                    {
                        ((Control)currentCamera.videoSourcePlayer).DoubleClick -= new EventHandler(videoSourcePlayer_DoubleClick);
                        this.panelCamera.Controls.Remove((Control)currentCamera.videoSourcePlayer);
                    }
                    if (currentCamera.videoSourcePlayer2 != null)
                    {
                        ((Control)currentCamera.videoSourcePlayer2).DoubleClick -= new EventHandler(videoSourcePlayer_DoubleClick);
                        this.panelCamera.Controls.Remove((Control)currentCamera.videoSourcePlayer2);
                    }
                    KhoiDongCamera.ChuanBiNgat(currentCamera);
                    currentCamera.SignalToStop();
                    currentCamera.Stop();
                    currentCamera.CameraError -= new CameraErrorEventHandler(camera_CameraError);
                }

                saveESTimer.Stop();
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " stop error: " + ex.ToString());
            }
        }
        #endregion

        #region xóa file ảnh an toàn
        // Ảnh gốc có thể đang được luồng khác giữ/đã ở trạng thái chờ xóa -> Windows trả "Access denied".
        // Bỏ qua lỗi này (file còn sót sẽ được dọn theo cơ chế xóa dữ liệu định kỳ), không làm hỏng luồng nhận dạng.
        private static void XoaFileAnToan(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    File.Delete(path);
            }
            catch (UnauthorizedAccessException) { }
            catch (IOException) { }
        }
        #endregion

        #region lưu khung hình
        // SaveCurrentVideoFrame của thư viện nén JPEG ngay trong khóa của trình phát; hàm vẽ (trên luồng giao diện)
        // cũng chờ khóa đó nên cả giao diện đứng theo. Ở đây chỉ chép khung hình trong khóa (vài ms), nén ở ngoài.
        private static bool LuuKhungHinh(Camera camera, string duongDan)
        {
            if (!(camera.videoSourcePlayer is SilverSea.Video.Tools.VideoSourcePlayer))
                return camera.SaveCurrentVideoFrame(duongDan);  // trình phát SDK: giữ cách chụp của thư viện

            // GetCurrentVideoFrame2 chép nguyên định dạng điểm ảnh; GetCurrentVideoFrame đổi sang 32 bit ngay trong khóa,
            // với ảnh 3K/4K mất 55-90 ms và luồng giải mã của camera phải chờ
            using (Bitmap khung = camera.GetCurrentVideoFrame2())
            {
                if (khung == null)
                    return false;
                khung.Save(duongDan, ImageFormat.Jpeg);
                return true;
            }
        }

        // Mỗi camera chỉ một lượt lưu khung hình cùng lúc: đĩa chậm thì bỏ lượt, không dồn tác vụ giữ ảnh lớn trong RAM
        private int dangLuuKhungHinh = 0;
        private bool LuuKhungHinhCuaCamera(string duongDan)
        {
            if (Interlocked.CompareExchange(ref dangLuuKhungHinh, 1, 0) != 0)
                return false;
            try
            {
                return !prepareToStop && LuuKhungHinh(currentCamera, duongDan);
            }
            finally
            {
                Interlocked.Exchange(ref dangLuuKhungHinh, 0);
            }
        }
        #endregion

        #region camera event
        private void camera_CameraError(object sender, string errorString)
        {
            LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " error: " + errorString);
        }

        private void videoSourcePlayer_DoubleClick(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                Camera camera = currentCamera;
                bool haiLuong = camera.EnableDualStream;
                try
                {
                    // frmViewCamera mặc định đọc luồng 2 khi bật "2 luồng"; luồng 2 không được tạo
                    // (vd. PanasonicPro chọn Luồng 0) thì cửa sổ trắng, nên cho đọc luồng 1
                    if (camera.videoSourcePlayer2 == null)
                        camera.EnableDualStream = false;

                    frmViewCamera frm = new frmViewCamera();
                    frm.CurrentCamera = camera;
                    frm.ShowDialog(this);
                }
                finally
                {
                    camera.EnableDualStream = haiLuong;
                }
            }
        }
        #endregion

        #region TimerCapture
        List<RangeTime> RangeTimesVungCam = new List<RangeTime>();   
        public void StartAnalyze()
        {
            if (currentCamera.CaptureMode == 1)
            {
                currentCamera.DisplayMotionRegion = true;
                detector1 = new MotionDetector(new TwoFramesDifferenceDetector(currentCamera.SuppressNoise), null);
                if (currentCamera.MotionRectangles != null && currentCamera.MotionRectangles.Length > 0)
                {
                    Rectangle[] motionZone1 = new Rectangle[1] { currentCamera.MotionRectangles[0] };
                    detector1.MotionZones = motionZone1;
                }

                alarmTimer1.Tick -= new EventHandler(alarmTimer1_Tick);
                alarmTimer1.Stop();
                alarmTimer1.Interval = 100;
                alarmTimer1.Tick += new EventHandler(alarmTimer1_Tick);
                alarmTimer1.Start();
                GC.KeepAlive(alarmTimer1);

                laneAnalyzeTimer1.Tick -= new EventHandler(laneAnalyzeTimer1_Tick);
                laneAnalyzeTimer1.Stop();
                laneAnalyzeTimer1.Interval = 100;
                laneAnalyzeTimer1.Tick += new EventHandler(laneAnalyzeTimer1_Tick);
                laneAnalyzeTimer1.Start();
                GC.KeepAlive(laneAnalyzeTimer1);
                MainForm.configs.LogInfo("Start Lane Analyze - " + currentCamera.Name);
            }
            else if(currentCamera.CaptureMode == 2)
            {
                autoCaptureTimer.Tick -= new EventHandler(autoCaptureTimer_Tick);
                autoCaptureTimer.Stop();
                autoCaptureTimer.Interval = MainForm.configs.timerNDKM;
                autoCaptureTimer.Tick += new EventHandler(autoCaptureTimer_Tick);
                autoCaptureTimer.Start();
                GC.KeepAlive(autoCaptureTimer);
            }

            RangeTimesVungCam.Clear();
            if (hieuUngAIs != null)
            {
                if (hieuUngAIs.BatDauVungCam != null && hieuUngAIs.KetThucVungCam != null && hieuUngAIs.BatDauVungCam != hieuUngAIs.KetThucVungCam)
                {
                    if (hieuUngAIs.BatDauVungCam > hieuUngAIs.KetThucVungCam) //Từ đêm tới sáng
                    {
                        RangeTime range = new RangeTime();
                        range.From = hieuUngAIs.BatDauVungCam;
                        range.To = new TimeSpan(23,59,59);

                        RangeTimesVungCam.Add(range);

                        RangeTime range2 = new RangeTime();
                        range2.From = new TimeSpan(0, 0, 0); 
                        range2.To = hieuUngAIs.KetThucVungCam;
                        RangeTimesVungCam.Add(range2);
                    }
                    else
                    {
                        RangeTime range = new RangeTime();
                        range.From = hieuUngAIs.BatDauVungCam;
                        range.To = hieuUngAIs.KetThucVungCam;

                        RangeTimesVungCam.Add(range);
                    }
                }
            }
        }

        public void StopAnalyze()
        {
            try
            {
                if (currentCamera != null)
                {
                    autoCaptureTimer.Tick -= new EventHandler(autoCaptureTimer_Tick);
                    autoCaptureTimer.Stop();

                    currentCamera.DisplayMotionRegion = false;

                    autoCaptureTimer.Tick -= new EventHandler(autoCaptureTimer_Tick);
                    autoCaptureTimer.Stop();

                    // stop laneAnalyze timer 1
                    laneAnalyzeTimer1.Tick -= new EventHandler(laneAnalyzeTimer1_Tick);
                    laneAnalyzeTimer1.Stop();

                    backgroundWorkerMotion1.CancelAsync();

                    // stop motion detection 1
                    alarmTimer1.Tick -= new EventHandler(alarmTimer1_Tick);
                    alarmTimer1.Stop();

                    // reset motion detector 1
                    if (detector1 != null)
                    {
                        detector1.Reset();
                        detector1 = null;
                    }

                    isSettingMotionZone1 = false;
                    MainForm.configs.LogInfo("Stop Lane Analyze - " + currentCamera.Name);
                }
                
            }
            catch (Exception ex)
            {
                LogError("Error while stop: " + ex.ToString());
            }
            
        }

        private DateTime lastTimeUpdateAITask = DateTime.UtcNow;
        private void autoCaptureTimer_Tick(object sender, EventArgs e)
        {
            if (currentCamera != null && !prepareToStop && !StaticPool.prepareToRestartOrShutdown)
            {
                // chụp + nén ảnh chạy nền: chạy trên luồng giao diện thì chặn việc vẽ mọi ô camera (giật hình ở danh sách).
                // Chế độ chụp theo chuyển động (laneAnalyze) cũng gọi ChupAnhAsync qua Task.Run như vậy.
                // Timer không chờ lượt trước xong (trước đây cũng vậy, vì timer không đợi hàm async void)
                Task.Run(() => ChupAnhAsync());

                // cập nhật số task đang xử lý
                if (DateTime.UtcNow.Subtract(lastTimeUpdateAITask).TotalMilliseconds > 1000)
                {
                    lastTimeUpdateAITask = DateTime.UtcNow;
                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.SafeInvoke(d => d.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]");
                }
            }
        }


        #region motion detection on camera 1
        private bool isSettingMotionZone1 = false;
        private DateTime lastTimeAnalyze1 = DateTime.Now;
        private bool lastMotionState1 = false;
        private bool isFirstMotionInSeries1 = false;
        //private DateTime lastTimeCapture1 = DateTime.Now;
        private void laneAnalyzeTimer1_Tick(object sender, EventArgs e)
        {
            if (!prepareToStop && !StaticPool.prepareToRestartOrShutdown)
            {
                int analyzeInterval = currentCamera.MotionDetectionInterval;
                if (analyzeInterval < 200)
                    analyzeInterval = 200;

                if (DateTime.Now.Subtract(lastTimeAnalyze1).TotalMilliseconds >= analyzeInterval)
                {
                    if (!backgroundWorkerMotion1.IsBusy)
                    {
                        lastTimeAnalyze1 = DateTime.Now;
                        backgroundWorkerMotion1.RunWorkerAsync();
                    }
                }
            }
        }

        private void backgroundWorkerMotion1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorkerMotion1.CancellationPending)
            {
                try
                {
                    if (!prepareToStop && !StaticPool.prepareToRestartOrShutdown && detector1 != null && currentCamera != null)
                    {
                        long detectionTime = 0;
                        string motionLevelString = "";
                        if (MainForm.configs.ProcessMotionDetection(
                            currentCamera,
                            ref detector1,
                            ref isSettingMotionZone1,
                            ref lastMotionState1,
                            ref detectionTime,
                            ref motionLevelString,
                            ref isFirstMotionInSeries1))
                        {
                            if (!prepareToStop && !StaticPool.prepareToRestartOrShutdown)
                            {
                                if (lblMotionLevel1.Text != motionLevelString)
                                    lblMotionLevel1.SafeInvoke(d => d.Text = motionLevelString);

                                if (lastMotionState1)
                                {
                                    //if (lastTimeCapture1 < DateTime.Now.AddMilliseconds(-currentCamera.CaptureInterval))
                                    {
                                        Task.Run(() => ChupAnhAsync());

                                        //lastTimeCapture1 = DateTime.Now;
                                    }

                                    if (lblMotionLevel1.ForeColor != Color.Red)
                                        lblMotionLevel1.SafeInvoke(d => d.ForeColor = Color.Red);

                                    // flash for 2 seconds
                                    flash1 = (int)(1 * (1000 / alarmTimer1.Interval));
                                }
                                else
                                {
                                    if (lblMotionLevel1.ForeColor != Color.Green)
                                        lblMotionLevel1.SafeInvoke(d => d.ForeColor = Color.Green);
                                }
                            }
                        }

                        labelDetectionTime1.SafeInvoke(d => d.Text = "DT: " + detectionTime);
                    }
                }
                catch (Exception ex)
                {
                    MainForm.configs.LogError(ex);
                }
                finally
                {
                    //GC.Collect();
                }
            }
        }
        #endregion

        // for flash boder of frame and motion rectangle when raise alarm event
        private void alarmTimer1_Tick(object sender, EventArgs e)
        {
            if (!prepareToStop && !StaticPool.prepareToRestartOrShutdown)
            {
                if (flash1 > 0 && currentCamera != null &&
                    currentCamera.videoSourcePlayer != null)
                {
                    currentCamera.videoSourcePlayer.MotionRectangleColor = (flash1 % 2 == 1) ? Color.Green : Color.Red;
                    flash1--;
                }
            }
        }
        #endregion

        #region Task Chup Anh
        private DateTime lastTimeXuLyKhuonMat = DateTime.UtcNow;
        private DateTime lastTimeXuLyBienSo = DateTime.UtcNow;
        private DateTime lastTimeXuLyDamDong = DateTime.UtcNow;
        private DateTime lastTimeXuLyVungCam = DateTime.UtcNow;
        private DateTime lastTimeXuLyDanhNhau = DateTime.UtcNow;
        private DateTime lastTimeXuLyChay = DateTime.UtcNow;
        private int khoiChayDangCho;    // 1 = camera đang có một lượt khói cháy chờ AI trả lời
        private DateTime lastTimeCoChay = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeCanhBaoKhauTrangKinhRam = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeXuLyNga = DateTime.UtcNow;
        private DateTime lastTimeXuLyRoiDi = DateTime.UtcNow;

        private async Task ChupAnhAsync()
        {
 
            try
            {
                //chỉ chụp ảnh xử lý camera từ 0->6 camera số 8 chạy đánh nhau dùng ứng dụng ngoài
                if (indexCamera <= 9)
                {
                    bool isTiepTuc = true;
                    //bool isTiepTuc = false;
                    //if (!MainForm.configs.isTachRiengKhuonMat)
                    //    isTiepTuc = true;
                    //else
                    //{                        
                    //    if (indexCamera < 4)
                    //        isTiepTuc = true;

                    //}
                    if (isTiepTuc && !StaticPool.prepareToRestartOrShutdown)
                    {
                        DateTime ngayGio = DateTime.Now;
                        //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " ===> start processing, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                        Stopwatch st = new Stopwatch();
                        st.Start();


                        if (currentCamera.FPS >= 1)
                        {
                            if (currentCamera.GPS != "" && !MainForm.configs.isKichHienThongTinBS && !MainForm.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao)
                            {
                                #region Kiểm tra xem camera đang được chọn sử dụng AI nào và check thời gian chụp gần nhất
                                bool isCoChupAnhKM = false;
                                bool isCoChupAnhDD = false;
                                bool isCoChupAnhKC = false;
                                bool isCoChupAnhBS = false;
                                bool isCoChupAnhVungCam = false;
                                bool isCoChupAnhDanhNhau = false;
                                bool isCoChupAnhNga = false;
                                bool isCoChupAnhRoiDi = false;

                                if (hieuUngAIs.isNDKhuonMat)
                                {
                                    if (hieuUngAIs.timerKhuonMat == 0 || DateTime.UtcNow.Subtract(lastTimeXuLyKhuonMat).TotalMilliseconds >= hieuUngAIs.timerKhuonMat)
                                    {
                                        lastTimeXuLyKhuonMat = DateTime.UtcNow;
                                        isCoChupAnhKM = true;
                                    }
                                }

                                if (hieuUngAIs.isNDBienSo)
                                {
                                    if (hieuUngAIs.timerBienSo == 0 || DateTime.UtcNow.Subtract(lastTimeXuLyBienSo).TotalMilliseconds >= hieuUngAIs.timerBienSo)
                                    {
                                        lastTimeXuLyBienSo = DateTime.UtcNow;
                                        isCoChupAnhBS = true;
                                    }
                                }

                                if (hieuUngAIs.isDamDong)
                                {
                                    if (DateTime.UtcNow.Subtract(lastTimeXuLyDamDong).TotalMilliseconds >= hieuUngAIs.timerDamDong)
                                    {
                                        lastTimeXuLyDamDong = DateTime.UtcNow;
                                        isCoChupAnhDD = true;
                                    }
                                }
                                if (hieuUngAIs.isVungCam)
                                {
                                    bool isTiepTucNhanDienVC = false;
                                    if (RangeTimesVungCam.Count > 0)
                                    {
                                        TimeSpan now = DateTime.Now.TimeOfDay;
                                        foreach (var item in RangeTimesVungCam)
                                        {
                                            if (now >= item.From && now <= item.To)
                                            {
                                                isTiepTucNhanDienVC = true;
                                                break;
                                            }
                                        }
                                    }
                                    else isTiepTucNhanDienVC = true;

                                    if (isTiepTucNhanDienVC)
                                    {
                                        if (DateTime.UtcNow.Subtract(lastTimeXuLyVungCam).TotalMilliseconds >= hieuUngAIs.timerVungCam)
                                        {
                                            lastTimeXuLyVungCam = DateTime.UtcNow;
                                            isCoChupAnhVungCam = true;
                                        }
                                    }
                                    
                                }

                                if (hieuUngAIs.isDanhNhau)
                                {
                                    if (DateTime.UtcNow.Subtract(lastTimeXuLyDanhNhau).TotalMilliseconds >= hieuUngAIs.timerDanhNhau)
                                    {
                                        lastTimeXuLyDanhNhau = DateTime.UtcNow;
                                        isCoChupAnhDanhNhau = true;
                                    }
                                }
                                if (hieuUngAIs.isChay)
                                {
                                    if (DateTime.UtcNow.Subtract(lastTimeXuLyChay).TotalMilliseconds >= hieuUngAIs.timerKhoiChay && DateTime.UtcNow.Subtract(lastTimeCoChay).TotalSeconds >= hieuUngAIs.tgKhoaGiua2CBKhoiChayLienTiep)
                                    {
                                        //Console.WriteLine($"Thoi gian giua 2 lan canh bao KC   {hieuUngAIs.tgKhoaGiua2CBKhoiChayLienTiep}");
                                        // camera đang có lượt khói cháy chờ AI thì bỏ lượt này
                                        if (Volatile.Read(ref khoiChayDangCho) == 0)
                                        {
                                            lastTimeXuLyChay = DateTime.UtcNow;
                                            isCoChupAnhKC = true;
                                        }
                                    }
                                }
                                if (hieuUngAIs.isNga)
                                {
                                    if (DateTime.UtcNow.Subtract(lastTimeXuLyNga).TotalMilliseconds >= hieuUngAIs.timerNga)
                                    {
                                        lastTimeXuLyNga = DateTime.UtcNow;
                                        isCoChupAnhNga = true;
                                    }
                                }
                                if (hieuUngAIs.isRoiDi)
                                {
                                    if (DateTime.UtcNow.Subtract(lastTimeXuLyRoiDi).TotalMilliseconds >= hieuUngAIs.timerRoiDi)
                                    {
                                        lastTimeXuLyRoiDi = DateTime.UtcNow;
                                        isCoChupAnhRoiDi = true;
                                    }
                                }
                                #endregion

                                // Nếu thỏa mãn điều kiện check có sử dụng AI và thời gian chụp sẽ thực hiện chụp ảnh để đưa vào xử lý AI
                                if (isCoChupAnhKM || isCoChupAnhDD || isCoChupAnhKC || isCoChupAnhBS || isCoChupAnhVungCam || isCoChupAnhDanhNhau || isCoChupAnhNga || isCoChupAnhRoiDi)
                                {
                                    //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " ===> start capture, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                                    // create image folder
                                    string imageFolder = MainForm.configs.CreateImageFolder("Cam" + currentCamera.ID);
                                    string anhGoc = imageFolder + "\\" + ngayGio.ToString("HHmmss_fff") + "_Cam" + currentCamera.ID.ToString() + "_View100ID_" + currentCamera.Chanel.ToString() + "_" + hieuUngAIs.maSoDiemGS.ToString() + "_" + hieuUngAIs.maSoHuongGS.ToString() + "BBAI.jpg";
                                    if (System.Windows.Forms.Application.ProductName.ToUpper().Contains("KM"))
                                    {
                                        anhGoc = imageFolder + "\\" + ngayGio.ToString("HHmmss_fff") + "_KM_Cam" + currentCamera.ID.ToString() + "_View100ID_" + currentCamera.Chanel.ToString() + "_" + hieuUngAIs.maSoDiemGS.ToString() + "_" + hieuUngAIs.maSoHuongGS.ToString() + "BBAI.jpg";
                                    }

                                    // Capture ảnh từ video để chờ nhận dạng AI
                                    bool checkLuuAnhGoc = false;
                                    if (currentCamera.FPS >= 1)
                                        checkLuuAnhGoc = LuuKhungHinhCuaCamera(anhGoc);

                                    if (checkLuuAnhGoc)
                                    {

                                        FileChoXoa fileChoXoa = new FileChoXoa();
                                        fileChoXoa.fileanh = anhGoc;
                                        string anhTC = "";
                                        //Kiểm tra có camera toàn cảnh thì chụp thêm camera toàn cảnh
                                        if (hieuUngAIs.indexCamToanCanh >= 0)
                                        {
                                            anhTC = anhGoc + "TC.jpg";
                                            bool checkLuuAnhTC = LuuKhungHinh(MainForm.configs.cameras[hieuUngAIs.indexCamToanCanh], anhTC);
                                            if (checkLuuAnhTC)
                                            {
                                                fileChoXoa.fileanhTC = anhTC;
                                            }
                                            else anhTC = "";
                                        }

                                        st.Stop();
                                        //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " ===> capture complete, " + st.ElapsedMilliseconds + " (ms)," + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                                        st.Restart();

                                        #region ndkm
                                        if (isCoChupAnhKM)
                                        {
                                            fileChoXoa.isCoNDKM = true;

                                            AnhChupNhanDang anhChupYeuCauNDKM = new AnhChupNhanDang();
                                            anhChupYeuCauNDKM.pathAnhChup = anhGoc;
                                            anhChupYeuCauNDKM.pathAnhChupTC = anhTC;
                                            anhChupYeuCauNDKM.ngayGio = ngayGio;
                                            anhChupYeuCauNDKM.CamID = currentCamera.ID;
                                            anhChupYeuCauNDKM.CameraidTruyenveView100 = currentCamera.GateID;

                                            await NhanDangKhuonMat(anhChupYeuCauNDKM);
                                        }
                                        #endregion

                                        #region ndbs
                                        if (isCoChupAnhBS)
                                        {
                                            fileChoXoa.isCoNDBS = true;

                                            AnhChupNhanDang anhChupYeuCauNDBS = new AnhChupNhanDang();
                                            anhChupYeuCauNDBS.pathAnhChup = anhGoc;
                                            anhChupYeuCauNDBS.pathAnhChupTC = anhTC;
                                            anhChupYeuCauNDBS.ngayGio = ngayGio;
                                            anhChupYeuCauNDBS.CamID = currentCamera.ID;
                                            anhChupYeuCauNDBS.CameraidTruyenveView100 = currentCamera.GateID;
                                            Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                            //if (currentCamera.DisplayMotionRegion)
                                            //{
                                            //    recGioiHan = currentCamera.GetMotionRectangles()[0];
                                            //}
                                            if (currentCamera.GetLPRRectangles() != null)
                                            {
                                                if (currentCamera.GetLPRRectangles().Length > 0)
                                                {
                                                    recGioiHan = currentCamera.GetLPRRectangles()[0];
                                                }
                                            }

                                            Task.Run(() => NhanDangBienSo(anhChupYeuCauNDBS, recGioiHan));
                                        }
                                        #endregion

                                        #region ndnguoi
                                        if (isCoChupAnhDD || isCoChupAnhVungCam || isCoChupAnhRoiDi)
                                        {
                                            fileChoXoa.isCoNDVungCam = isCoChupAnhVungCam;
                                            fileChoXoa.isCoNDDamDong = isCoChupAnhDD;
                                            Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);
                                            //if (currentCamera.DisplayMotionRegion)
                                            //{
                                            //    recGioiHan = currentCamera.GetMotionRectangles()[0];
                                            //}
                                            if (currentCamera.GetLPRRectangles() != null)
                                            {
                                                if (currentCamera.GetLPRRectangles().Length > 0)
                                                {
                                                    recGioiHan = currentCamera.GetLPRRectangles()[0];
                                                }
                                            }

                                            Task.Run(() => NhanDangAINguoi(isCoChupAnhVungCam, isCoChupAnhDD, isCoChupAnhRoiDi, anhGoc, ngayGio, recGioiHan));
                                        }
                                        #endregion

                                        #region khói cháy
                                        if (isCoChupAnhKC)
                                        {
                                            fileChoXoa.isCoNDChay = true;
                                            Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);
                                            //if (currentCamera.DisplayMotionRegion)
                                            //{
                                            //    recGioiHan = currentCamera.GetMotionRectangles()[0];
                                            //}
                                            //if (currentCamera.GetLPRRectangles() != null)
                                            //{
                                            //    if (currentCamera.GetLPRRectangles().Length > 0)
                                            //    {
                                            //        recGioiHan = currentCamera.GetLPRRectangles()[0];
                                            //    }
                                            //}

                                            Rectangle[] cacVung;
                                            if (hieuUngAIs.chiaNhoKhungHinh)
                                            {
                                                // chỉ đọc phần đầu file lấy kích thước, không giải mã cả ảnh
                                                using (var luong = new FileStream(anhGoc, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                                                using (Image image = Image.FromStream(luong, false, false))
                                                {
                                                    // Lấy thông số width và height
                                                    int width = image.Width;
                                                    int height = image.Height;
                                                    cacVung = new Rectangle[]
                                                    {
                                                        new Rectangle(0, 0, (int)(width * 0.7), (int)(height * 0.7)),
                                                        new Rectangle((int)(width * 0.3), 0, (int)(width * 0.7), (int)(height * 0.7)),
                                                        new Rectangle((int)(width * 0.3), (int)(height * 0.3), (int)(width * 0.7), (int)(height * 0.7)),
                                                        new Rectangle(0, (int)(height * 0.3), (int)(width * 0.7), (int)(height * 0.7))
                                                    };
                                                }
                                            }
                                            else
                                            {
                                                cacVung = new Rectangle[] { recGioiHan };
                                            }
                                            // ảnh gốc dùng chung với AI khác thì không xóa sớm (AI kia còn đọc), để worker dọn file xử lý sau
                                            bool chiCoKhoiChay = !(isCoChupAnhKM || isCoChupAnhBS || isCoChupAnhVungCam || isCoChupAnhDD
                                                || isCoChupAnhRoiDi || isCoChupAnhNga || isCoChupAnhDanhNhau);
                                            GuiNhanDangKhoiChay(anhGoc, ngayGio, cacVung, hieuUngAIs.reCheck, hieuUngAIs.gioiHan, chiCoKhoiChay);

                                        }
                                        #endregion

                                        #region nhận dạng ngã
                                        if (isCoChupAnhNga)
                                        {
                                            fileChoXoa.isCoNDNga = true;
                                            Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                            if (hieuUngAIs.thuatToanNga == 0)
                                                //nhanDangNga(bienSoInfor, recGioiHan);
                                                Task.Run(() => nhanDangNga(anhGoc, ngayGio, recGioiHan));
                                            else if (hieuUngAIs.thuatToanNga == 1)
                                                //nhanDangNga_Nguoi_Only(bienSoInfor, recGioiHan);
                                                Task.Run(() => nhanDangNga_Nguoi_Only(anhGoc, ngayGio, recGioiHan));

                                            //Task.Run(() => NhanDangAIKhoiChay(anhGoc, ngayGio, recGioiHan));
                                        }
                                        #endregion

                                        // Ở chế độ bình thường, mặc định file ảnh chụp sẽ được xóa đi
                                        // Ở chế độ test, sẽ không xóa ảnh file ảnh chụp sẽ được lưu lại
                                        // isTestKhongXoaAnh = false  ===> nghĩa là có thêm ảnh vào hàng đợi để xóa
                                        // isTestKhongXoaAnh =  true  ===> nghĩa là ko thêm ảnh vào để xóa
                                        if (!MainForm.configs.isTestKhongXoaAnh)
                                        {
                                            if (listFileChoXoas.Count > 1000)
                                            {
                                                listFileChoXoas.Clear();
                                            }
                                            listFileChoXoas.TryAdd(fileChoXoa, DateTime.Now);
                                        }
                                    }
                                    else
                                    {
                                        // Lưu ảnh không thành công
                                        st.Stop();
                                        LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " ===> capture failed, " + st.ElapsedMilliseconds + " (ms)," + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                                        st.Restart();
                                    }
                                }
                            }
                        }

                        st.Stop();
                        if(MainForm.configs.thoigianStartPhanMem.AddMinutes(2) < DateTime.Now && MainForm.configs.gioiHanTongThoiGianNhanDang > 2000 && st.ElapsedMilliseconds > MainForm.configs.gioiHanTongThoiGianNhanDang)
                        {
                            ////LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " ===> end processing, total time: " + st.ElapsedMilliseconds.ToString() + " ms");
                            //Configuration.logger.Information("Khởi động lại phần mềm vì lỗi tổng thời gian nhận dạng " + st.ElapsedMilliseconds.ToString() + "/" + MainForm.configs.gioiHanTongThoiGianNhanDang);
                            ////StaticPool.prepareToRestartOrShutdown = true;
                            ////StaticPool.isRestartAppByError = true;
                            Configuration.logger.Information("Khởi động lại camera vì lỗi tổng thời gian nhận dạng " + st.ElapsedMilliseconds.ToString() + "/" + MainForm.configs.gioiHanTongThoiGianNhanDang);
                            MainForm.configs.thoigianTamHoanXuLy = DateTime.Now.AddSeconds(10);
                        }
                        else
                            LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " ===> end processing, total time: " + st.ElapsedMilliseconds.ToString() + " ms");
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", ChupAnh error: " + ex.ToString());
            }
        }
        #endregion


        private void btnImageSetting_Click(object sender, EventArgs e)
        {
            if (MainForm.configs.currentUser != null)
            {
                if (currentCamera != null)
                {
                    frmImageSetting frm = new frmImageSetting();
                    frm.Text = currentCamera.Name;
                    frm.CurrentCamera = currentCamera;
                    frm.StopCameraOnClosing = false;
                    frm.indexCam = indexCamera;
                    frm.EnablePlateLocationSetting = true;
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        StopAnalyze();

                        // lấy các setting AI của camera
                        hieuUngAIs = DocHieuUngAI(currentCamera.GPS);
                        selected_ai = get_selected_ai_description(hieuUngAIs);
                        labelCameraName.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]";

                        if (hieuUngAIs.isVungCam && StaticPool.isCoVungCam)
                        {
                            MainForm.configs.isCoDD = true;
                            currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungCam;
                        }
                        else if (hieuUngAIs.isChay && StaticPool.isCoKhoiChay)
                        {
                            ///MainForm.configs.isCoDD = true;
                            currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungChay;
                        }
                        else
                        {
                            currentCamera.MotionPolygonPoints = null;
                        }

                        if (currentCamera.CaptureMode == 0)
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkGreen);
                        else if (currentCamera.CaptureMode == 1)
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkBlue);
                        else if (currentCamera.CaptureMode == 2)
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkOrange);
                        else
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.Red);

                        labelDetectionTime1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);
                        lblMotionLevel1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);

                        StartAnalyze();
                    }

                    panelCamera.Controls.Clear();
                    if (currentCamera.EnableDualStream)
                    {
                        if (currentCamera.DisplayStream == 2)
                        {
                            if (currentCamera.videoSourcePlayer2 != null)
                            {
                                ((Control)currentCamera.videoSourcePlayer2).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);
                                ((Control)currentCamera.videoSourcePlayer2).Dock = DockStyle.Fill;
                                this.panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer2);
                            }
                        }
                        else
                        {
                            if (currentCamera.videoSourcePlayer != null)
                            {
                                ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);
                                ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                                this.panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer);
                            }
                        }
                    }
                    else
                    {
                        if (currentCamera.videoSourcePlayer != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);
                            ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                            this.panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer);
                        }
                    }
                }
            }
        }

        #region log
        private void LogInfo_Debug(string infoString)
        {
            if (StaticPool.enableDebug)
                Configuration.logger.Information(infoString);
        }

        private void LogInfo(string infoString)
        {
            Configuration.logger.Information(infoString);
        }

        private void LogError(Exception ex)
        {
            Configuration.logger.Error(ex.ToString());
        }

        private void LogError(string errorString)
        {
            Configuration.logger.Error(errorString);
        }
        #endregion

        private void ucCamera_Load(object sender, EventArgs e)
        {
            
        }
    }
}
