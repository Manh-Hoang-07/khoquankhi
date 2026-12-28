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
using VexTile.ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using Newtonsoft.Json;
using RestSharp;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;
using STM_AnNinh.Core;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Setup.Devices;
using STM_AnNinh.Cameras.Support;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Files;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Video;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Forms.QuickAdd;
using STM_AnNinh.Integration.Api;

namespace STM_AnNinh.Cameras
{
    public delegate void NhanDangBSCompleteEventHandler(object sender, List<KetQuaObjectAI> listKQBienSos);
    public delegate void NhanDangKMCompleteEventHandler(object sender, List<KetQuaObjectAI> listKQKhuonMats);
    public delegate void NhanDangDamDongCompleteEventHandler(object sender, KetQuaObjectAI kqDamDong);
    public delegate void NhanDangVungCamCompleteEventHandler(object sender, KetQuaObjectAI kqVungCam);
    // Event NhanDangDanhNhauCompleteEvent đã bỏ: không ai subscribe, không ai raise (kiểu dáng nhau chưa có kênh đẩy về MainForm).
    public delegate void NhanDangKhoiChayCompleteEventHandler(object sender, KetQuaObjectAI kqKhoiChay);
    public delegate void NhanDangKhauTrangKinhRamCompleteEventHandler(object sender, KetQuaObjectAI kqAnNinh);
    public delegate void NhanDangNgaCompleteEventHandler(object sender, KetQuaObjectAI kqNga);
    public delegate void NhanDangRoiDiCompleteEventHandler(object sender, KetQuaObjectAI kqRoiDi);
    public partial class ucCamera : UserControl
    {
        private delegate void BitmapDelegate(Bitmap theBitmap);
        private delegate void VoidDelegate();

        private bool prepareToStop = false;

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

        /// <summary>Mã điểm giám sát ghi vào sự kiện (point_code) lấy từ điểm giám sát đã gán cho camera; ô "mã điểm GS" trong cài đặt ảnh đã ẩn nên giá trị lưu ở đó thường là 0/-1.</summary>
        void DongBoMaDiemGS()
        {
            if (currentDiemGS != null && currentDiemGS.MaSoDiemGS > 0) hieuUngAIs.maSoDiemGS = currentDiemGS.MaSoDiemGS;
        }

        public ConcurrentDictionary<FileChoXoa,DateTime> listFileChoXoas = new ConcurrentDictionary<FileChoXoa, DateTime>();

        public ConcurrentDictionary<string, string> listFileCoDuLieu_KMs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_BSs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_DamDongs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_VungCams = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_DanhNhaus = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_Ngas = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_RoiDis = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_CamChe = new ConcurrentDictionary<string, string>();
        // ảnh gốc đã lưu sự kiện khói cháy / vũ khí (original_image_file trỏ tới)
        private readonly ConcurrentDictionary<string, string> fireWeaponEventFrames = new ConcurrentDictionary<string, string>();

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
            get { return apiIndex; }
            set { apiIndex = value; }
        }

        public event NhanDangKMCompleteEventHandler NhanDangKMCompleteEvent;
        public event NhanDangKhauTrangKinhRamCompleteEventHandler NhanDangKhauTrangKinhCompleteEvent;
        public event NhanDangBSCompleteEventHandler NhanDangBSCompleteEvent;
        public event NhanDangDamDongCompleteEventHandler NhanDangDamDongCompleteEvent;
        public event NhanDangKhoiChayCompleteEventHandler NhanDangKhoiChayCompleteEvent;
        public event NhanDangVungCamCompleteEventHandler NhanDangVungCamCompleteEvent;
        public event NhanDangNgaCompleteEventHandler NhanDangNgaCompleteEvent;
        public event NhanDangRoiDiCompleteEventHandler NhanDangRoiDiCompleteEvent;

        private MotionDetector detector1 = null;                                                    // motion detector (for analyze lane 1)
        private System.Windows.Forms.Timer laneAnalyzeTimer1 = new System.Windows.Forms.Timer();    // analyze lane 1
        private System.Windows.Forms.Timer alarmTimer1 = new System.Windows.Forms.Timer();          // counter used for flashing
        private int flash1 = 0;

        public ucCamera()
        {
            InitializeComponent();
            // camera chạy lại sau khi đã đăng nhập, hoặc không mở được, vẫn phải hiện đúng nút
            UpdateTileButtons(AccessManager.currentUser != null);
        }

        // Vùng PAR là polygon (List<Point_xy>); MotionPolygonPoints cần List<Point>.
        // Không có vùng hoặc chưa đủ 2 điểm thì trả null để VeNhanhOCamera không vẽ.
        private static List<Point> ParPolygonPoints(HieuUngAI hieuUngAI)
        {
            var dau = (hieuUngAI?.PARRegions ?? new List<ObjectPolygon>()).FirstOrDefault();
            if (dau?.regions == null || dau.regions.Count < 2) return null;
            var points = new List<Point>(dau.regions.Count);
            foreach (var p in dau.regions)
                points.Add(new Point(p.x, p.y));
            return points;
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
            return UserError.Text(ex);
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

        // Lúc camera bắt đầu phát; nguồn là file video thì dùng để biết lúc phát hiện file đang phát tới giây nào
        private DateTime thoiDiemBatDauPhat = DateTime.Now;

        /// <summary>
        /// Ghi video cảnh báo ra <paramref name="output"/> (không chặn). Camera thật: ghi luồng "Link ghi hình" từ lúc này.
        /// Camera nguồn là file video: cắt đoạn file đang phát tại <paramref name="eventTime"/>.
        /// "Link ghi hình" để trống thì lấy theo nguồn camera (<see cref="DefaultRecordingLink"/>).
        /// Cảnh báo dồn dập, camera mất kết nối...: xem <see cref="STM_AnNinh.Core.Video.AlertVideoRecorder"/>.
        /// </summary>
        private readonly object videoLock = new object();
        private DateTime videoEventTime = DateTime.MinValue;    // mốc của lần ghi video gần nhất
        private string videoOutput;                             // file video của lần ghi đó

        private void GhiVideoCanhBao(string output, DateTime eventTime)
        {
            // Tắt ghi video thì dừng ngay, không gọi ffmpeg / không chờ chép file
            if (hieuUngAIs == null || !hieuUngAIs.isGhiVideo)
                return;
            // Một khung hình có nhiều đối tượng thì ra nhiều sự kiện cùng mốc thời gian: ghi video một lần rồi chép cho các sự kiện còn lại,
            // thay vì ghi lại nhiều lần ra các file giống hệt nhau (mỗi lần với luồng thật là một kết nối ffmpeg riêng)
            string nguon = null;
            lock (videoLock)
            {
                if (eventTime == videoEventTime && videoOutput != null)
                    nguon = videoOutput;
                else
                {
                    videoEventTime = eventTime;
                    videoOutput = output;
                }
            }
            if (nguon != null)
            {
                if (ChepVideoDaGhi(nguon, output))
                    return;
                // lần ghi đầu không ra file (lỗi / quá hạn): tự ghi
            }
            GhiVideoCanhBaoMoi(output, eventTime);
        }

        /// <summary>Chờ file video của sự kiện cùng khung hình ghi xong rồi chép sang <paramref name="output"/>; false nếu chờ quá hạn.</summary>
        private bool ChepVideoDaGhi(string nguon, string output)
        {
            try
            {
                if (File.Exists(output))
                    return true;
                DateTime hetHan = DateTime.UtcNow.AddSeconds(Math.Max(5, Math.Min(120, hieuUngAIs.recordSeconds)) + 90);
                while (DateTime.UtcNow < hetHan)
                {
                    if (File.Exists(nguon))     // file thật chỉ xuất hiện khi ffmpeg đã ghi xong (đổi tên từ .tmp)
                    {
                        File.Copy(nguon, output, false);
                        return true;
                    }
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Không chép được video cảnh báo cùng khung hình", ex);
            }
            return false;
        }

        private void GhiVideoCanhBaoMoi(string output, DateTime eventTime)
        {
            string link = hieuUngAIs.linkGhiHinh;
            if (string.IsNullOrWhiteSpace(link))
                link = DefaultRecordingLink();
            double? offset = null;
            if (currentCamera != null && currentCamera.CameraType == CameraType.VideoFile)
                offset = Math.Max(0, (eventTime - thoiDiemBatDauPhat).TotalSeconds);
            BoGhiVideo.Record(output, link, hieuUngAIs.recordSeconds, offset);
        }

        /// <summary>
        /// Link dùng khi camera để trống "Link ghi hình": nguồn là file video thì chính file đó; camera thật thì luồng đang xem trực tiếp,
        /// không đọc được thì nguồn rtsp đã khai hoặc đường dẫn rtsp mặc định của hãng. "" nếu không suy ra được.
        /// </summary>
        private string DefaultRecordingLink()
        {
            if (currentCamera == null) return "";
            string source = (currentCamera.VideoSource ?? "").Trim().Trim('"');
            if (currentCamera.CameraType == CameraType.VideoFile || (source.Length > 0 && File.Exists(source)))
                return source;

            var player = currentCamera.videoSourcePlayer as SilverSea.Video.Tools.VideoSourcePlayer;
            string live = player != null && player.VideoSource != null ? (player.VideoSource.Source ?? "").Trim() : "";
            foreach (string url in new[] { live, source })
                if (url.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                    return WithAccount(url);

            // nguồn chỉ khai IP / tên máy
            if (source.Length == 0 || source.IndexOfAny(new[] { '/', '\\', ' ' }) >= 0) return "";
            string path = DefaultRtspPath(currentCamera.CameraType);
            return path == null ? "" : WithAccount("rtsp://" + source.Split(':')[0] + ":554/" + path);
        }

        private static string DefaultRtspPath(CameraType type)
        {
            switch (type)
            {
                case CameraType.HIKVISION: return "Streaming/Channels/101";
                case CameraType.Dahua:
                case CameraType.KBVision: return "cam/realmonitor?channel=1&subtype=0";
                case CameraType.UNIVIEW: return "unicast/c1/s0/live";
                case CameraType.AXIS: return "axis-media/media.amp";
                case CameraType.Panasonic:
                case CameraType.PanasonicPro:
                case CameraType.IPRO: return "MediaInput/h264/stream_1";
                default: return null;
            }
        }

        // thêm tài khoản của camera vào link nếu link chưa có
        private string WithAccount(string url)
        {
            string user = currentCamera.Login ?? "", pass = currentCamera.Password ?? "";
            Uri uri;
            if (user.Length == 0 || !Uri.TryCreate(url, UriKind.Absolute, out uri) || uri.UserInfo.Length > 0) return url;
            int host = url.IndexOf("://", StringComparison.Ordinal) + 3;
            return url.Substring(0, host) + Uri.EscapeDataString(user) + (pass.Length > 0 ? ":" + Uri.EscapeDataString(pass) : "") + "@" + url.Substring(host);
        }

        private STM_AnNinh.Core.Video.AlertVideoRecorder boGhiVideo;
        private STM_AnNinh.Core.Video.AlertVideoRecorder BoGhiVideo
        {
            get
            {
                if (boGhiVideo == null)
                    Interlocked.CompareExchange(ref boGhiVideo,
                        new STM_AnNinh.Core.Video.AlertVideoRecorder(currentCamera != null ? currentCamera.Name + " (ID " + currentCamera.ID + ")" : ""), null);
                return boGhiVideo;
            }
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
                    UpdateTileButtons(AccessManager.currentUser != null);

                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]";
                    if (hieuUngAIs.isNDKhuonMat)
                        AppState.configs.isCoKM = true;
                    if (hieuUngAIs.isNDBienSo)
                        AppState.configs.isCoBS = true;

                    // hiển thị vùng cấm
                    if (hieuUngAIs.isVungCam && StaticPool.isCoVungCam)
                    {
                        AppState.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungCam;
                    }
                    else if (hieuUngAIs.isChay && StaticPool.isCoKhoiChay)
                    {
                        ///AppState.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungChay;
                    }
                    else if (hieuUngAIs.isRoiDi && StaticPool.isCoNguoiRoiViTri)
                    {
                        ///AppState.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyRoiDi;
                    }
                    else if (hieuUngAIs.isDacTrungNguoi && StaticPool.isCoNguoiPar)
                    {
                        // Vùng PAR (người toàn thân): ưu tiên thấp nhất, chỉ vẽ khi
                        // không có vùng cấm / lửa / rời vị trí và đã vẽ vùng PAR.
                        currentCamera.MotionPolygonPoints = ParPolygonPoints(hieuUngAIs);
                    }
                    else
                    {
                        currentCamera.MotionPolygonPoints = null;
                    }
                    // start camera
                    currentCamera.CameraError += new CameraErrorEventHandler(camera_CameraError);
                    currentCamera.ShowOverlayFrameRate = true;
                    // ô nhỏ ở danh sách: vẽ nhanh (nội suy thấp), chỉ ảnh hưởng hình hiển thị, không ảnh hưởng ảnh chụp cho AI
                    currentCamera.FastRendering = true;

                    if (currentCamera.LaneLocation != "")
                        tenCameras = currentCamera.LaneLocation;

                    // lay cac thong tin ve diem giam sat
                    // camera chưa gán điểm giám sát -> GetDiemGiamSatByTenDiemGS trả null, các chỗ dùng currentDiemGS.* sẽ lỗi và bị nuốt (không hiện cảnh báo)
                    currentDiemGS = MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(tenCameras) ?? new DiemGS();
                    DongBoMaDiemGS();

                    {
                        // chỉ khi checkbox qua web được tích thì đi qua relay; không tích thì Start() trực tiếp như cũ
                        KhoiDongCamera.Chay(currentCamera, hieuUngAIs != null && hieuUngAIs.isQuaWeb);
                        thoiDiemBatDauPhat = DateTime.Now;
                        if (currentCamera.videoSourcePlayer != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer).Name = "videoSourcePlayer";
                            ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                            ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);

                            panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer);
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

                    pnlInfoText.SafeInvoke(d => ShowMotionInfo(currentCamera.CaptureMode == 1));
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi khởi động camera", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                if (hieuUngAIs.isVuKhi && StaticPool.isCoVuKhi)
                    selected_ai += "VK,";

                //    //System.Windows.Forms.Application.Exit();

                if (hieuUngAIs.isDanhNhau)
                {
                    if (hieuUngAIs.isDamDong)
                    {
                        if (hieuUngAIs.isVungCam)
                        {
                            selected_ai += "ĐN,ĐĐ,VC(" + numOfHeadTask + "),";
                        }
                        else
                        {
                            selected_ai += "ĐN,ĐĐ(" + numOfHeadTask + "),";
                        }
                    }
                    if (hieuUngAIs.isVungCam)
                    {
                        selected_ai += "ĐN,VC(" + numOfHeadTask + "),";
                    }
                }
                else
                {
                    if (hieuUngAIs.isDamDong)
                    {
                        if (hieuUngAIs.isVungCam)
                        {
                            selected_ai += "ĐĐ,VC(" + numOfHeadTask + "),";
                        }
                        else
                        {
                            selected_ai += "ĐĐ(" + numOfHeadTask + "),";
                        }
                    }
                    if (hieuUngAIs.isVungCam)
                    {
                        selected_ai += "VC(" + numOfHeadTask + "),";
                    }
                }

                if (selected_ai.EndsWith(","))
                    selected_ai = selected_ai.Substring(0, selected_ai.Length - 1);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong get_selected_ai_description", ex);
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
                    // đóng phiên chuyển tiếp trước, để trình phát không treo chờ dữ liệu từ camera
                    KhoiDongCamera.ChuanBiNgat(currentCamera);
                    currentCamera.SignalToStop();
                }
            }
            catch (Exception ex)
            {
                // camera lỗi không được làm đứt chuỗi ngắt / lưu / chạy lại của bên gọi
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi gửi tín hiệu dừng camera", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                    // đóng phiên chuyển tiếp trước khi ngắt luồng
                    KhoiDongCamera.ChuanBiNgat(currentCamera);
                    currentCamera.SignalToStop();
                    currentCamera.Stop();
                    currentCamera.CameraError -= new CameraErrorEventHandler(camera_CameraError);
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi dừng camera", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion

        #region xóa file ảnh an toàn
        // Ảnh gốc có thể đang được luồng khác giữ/đã ở trạng thái chờ xóa -> Windows trả "Access denied".
        // Bỏ qua lỗi này (file còn sót sẽ được dọn theo cơ chế xóa dữ liệu định kỳ), không làm hỏng luồng nhận dạng.
        private void XoaFileAnToan(string path)
        {
            try
            {
                // ảnh dùng chung nhiều AI: AI khác không thấy gì cũng không được xóa ảnh mà khói cháy / vũ khí còn chờ AI
                // hoặc đã có sự kiện. Xét pendingFireFrame trước: lượt khói cháy đánh dấu sự kiện xong mới bỏ cờ chờ
                if (!string.IsNullOrEmpty(path) && path != pendingFireFrame && !fireWeaponEventFrames.ContainsKey(path) && File.Exists(path))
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

        /// <summary>
        /// Dọn các ảnh chụp đã đủ tuổi: ảnh có dữ liệu nhận dạng thì giữ lại (chỉ bỏ cờ), ảnh không có thì đưa vào hàng đợi xóa.
        /// Mỗi mục được "nhận" bằng TryRemove trước khi xử lý nên gọi từ nhiều luồng cũng không xử lý trùng.
        /// </summary>
        public void DonFileChoXoa(double tuoiToiThieuGiay)
        {
            DateTime gioiHan = DateTime.Now.AddSeconds(-tuoiToiThieuGiay);
            ConcurrentDictionary<string, string>[] cacDanhSachCoDuLieu =
            {
                listFileCoDuLieu_KMs, listFileCoDuLieu_BSs, listFileCoDuLieu_DamDongs, listFileCoDuLieu_VungCams,
                listFileCoDuLieu_DanhNhaus, listFileCoDuLieu_Ngas, listFileCoDuLieu_RoiDis, fireWeaponEventFrames,
                listFileCoDuLieu_CamChe
            };

            foreach (FileChoXoa fileChoXoa in listFileChoXoas.Keys)
            {
                // khói cháy / biển số / ngã còn chờ AI thì chưa xét, để lượt dọn sau
                if (fileChoXoa.ngaygio > gioiHan || fileChoXoa.fileanh == pendingFireFrame
                    || platePendingFrames.ContainsKey(fileChoXoa.fileanh) || fallPendingFrames.ContainsKey(fileChoXoa.fileanh)
                    || parPendingFrames.ContainsKey(fileChoXoa.fileanh))
                    continue;

                DateTime outDT;
                if (!listFileChoXoas.TryRemove(fileChoXoa, out outDT))
                    continue;

                bool isXoaFile = true;
                string temp;
                foreach (var danhSach in cacDanhSachCoDuLieu)
                {
                    if (danhSach.TryRemove(fileChoXoa.fileanh, out temp))
                        isXoaFile = false;
                }

                if (isXoaFile)
                {
                    AppState.recycleController.AddFile(fileChoXoa.fileanh);
                    if (!string.IsNullOrEmpty(fileChoXoa.fileanhTC))
                        AppState.recycleController.AddFile(fileChoXoa.fileanhTC);
                }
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
            AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi camera", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, error = errorString });
            try { STM_AnNinh.Core.Monitoring.MachineHealthTracker.CameraError(currentCamera.ID, errorString); } catch { }
        }

        private void videoSourcePlayer_DoubleClick(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                Camera camera = currentCamera;
                bool haiLuong = camera.EnableDualStream;
                try
                {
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
                AppLog.Add(LogType.Info, LogModule.Camera, "Start Lane Analyze", data: new { cameraName = currentCamera.Name });
            }
            else if(currentCamera.CaptureMode == 2)
            {
                autoCaptureTimer.Tick -= new EventHandler(autoCaptureTimer_Tick);
                autoCaptureTimer.Stop();
                autoCaptureTimer.Interval = AppState.configs.timerNDKM;
                autoCaptureTimer.Tick += new EventHandler(autoCaptureTimer_Tick);
                autoCaptureTimer.Start();
                GC.KeepAlive(autoCaptureTimer);
            }

            RangeTimesVungCam.Clear();
            if (hieuUngAIs != null)
            {
                if (hieuUngAIs.BatDauVungCam != hieuUngAIs.KetThucVungCam)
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
                    AppLog.Add(LogType.Info, LogModule.Camera, "Stop Lane Analyze", data: new { cameraName = currentCamera.Name });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Error while stop", ex);
            }
        }

        private DateTime lastTimeUpdateAITask = DateTime.UtcNow;
        private void autoCaptureTimer_Tick(object sender, EventArgs e)
        {
            if (currentCamera != null && !prepareToStop && !StaticPool.prepareToRestartOrShutdown)
            {
                // bằng chứng "camera đang hoạt động": có lượt chụp theo nhịp timer = còn nhận được hình
                try { STM_AnNinh.Core.Monitoring.MachineHealthTracker.FrameReceived(currentCamera.ID); } catch { }

                // chụp + nén ảnh chạy nền: chạy trên luồng giao diện thì chặn việc vẽ mọi ô camera (giật hình ở danh sách).
                // Chế độ chụp theo chuyển động (laneAnalyze) cũng gọi ChupAnhAsync qua Task.Run như vậy.
                // Timer không chờ lượt trước xong; giới hạn số lượt đang chạy (ChayLuotChup) để AI chậm không làm dồn hàng nghìn task
                ChayLuotChup();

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
                        if (MotionProcessor.ProcessMotionDetection(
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
                                    {
                                        ChayLuotChup();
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
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong backgroundWorkerMotion1_DoWork", ex);
                }
                finally
                {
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
        private DateTime lastTimeXuLyVuKhi = DateTime.UtcNow;
        private DateTime lastTimeCoVuKhi = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeCanhBaoKhauTrangKinhRam = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeXuLyNga = DateTime.UtcNow;
        private DateTime lastTimeXuLyRoiDi = DateTime.UtcNow;
        private DateTime lastTimeXuLyPar = DateTime.UtcNow;
        private DateTime lastTimeXuLyCamChe = DateTime.UtcNow;

        /// <summary>Số lượt chụp + nhận dạng tối đa đang chạy cùng lúc của một camera (giống SoTaskAIToiDa bản tham khảo).</summary>
        private const int SoLuotChupToiDa = 4;
        private int soLuotChupDangChay;
        private long soLuotChupBoQua;

        /// <summary>Chạy một lượt chụp trên luồng nền; đã đủ SoLuotChupToiDa lượt chưa xong (AI phản hồi chậm) thì bỏ lượt này.</summary>
        private void ChayLuotChup()
        {
            if (Interlocked.Increment(ref soLuotChupDangChay) > SoLuotChupToiDa)
            {
                Interlocked.Decrement(ref soLuotChupDangChay);
                long n = Interlocked.Increment(ref soLuotChupBoQua);
                if (n == 1 || n % 200 == 0)
                    AppLog.Add(LogType.Debug, LogModule.Camera, "Bỏ lượt chụp vì các lượt trước chưa xử lý xong", data: new { cameraId = currentCamera.ID, skipped = n, limit = SoLuotChupToiDa });
                return;
            }
            Task.Run(async () =>
            {
                try { await ChupAnhAsync(); }
                finally { Interlocked.Decrement(ref soLuotChupDangChay); }
            });
        }

        private async Task ChupAnhAsync()
        {
            try
            {
                bool isTiepTuc = true;

                if (isTiepTuc && !StaticPool.prepareToRestartOrShutdown)
                {
                    DateTime ngayGio = DateTime.Now;

                    Stopwatch st = new Stopwatch();
                    st.Start();

                    if (currentCamera.FPS >= 1)
                    {
                        if (currentCamera.GPS != "" && !AppState.configs.isKichHienThongTinBS && !AppState.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao)
                        {
                            #region Kiểm tra xem camera đang được chọn sử dụng AI nào và check thời gian chụp gần nhất
                            bool isCoChupAnhKM = false;
                            bool isCoChupAnhDD = false;
                            bool isCoChupAnhKC = false;
                            bool isCoChupAnhVK = false;
                            bool isCoChupAnhBS = false;
                            bool isCoChupAnhVungCam = false;
                            bool isCoChupAnhDanhNhau = false;
                            bool isCoChupAnhNga = false;
                            bool isCoChupAnhRoiDi = false;
                            bool isCoChupAnhPar = false;
                            bool isCoChupAnhCamChe = false;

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

                            // PAR (người toàn thân): AI riêng, riêng với khuôn mặt và biển số.
                            // PersonDetection=false trong features.json thì tắt cả máy.
                            if (hieuUngAIs.isDacTrungNguoi && StaticPool.isCoNguoiPar)
                            {
                                if (hieuUngAIs.timerDacTrungNguoi == 0 || DateTime.UtcNow.Subtract(lastTimeXuLyPar).TotalMilliseconds >= hieuUngAIs.timerDacTrungNguoi)
                                {
                                    lastTimeXuLyPar = DateTime.UtcNow;
                                    isCoChupAnhPar = true;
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
                                    // camera đang có lượt khói cháy chờ AI thì bỏ lượt này
                                    if (Volatile.Read(ref khoiChayDangCho) == 0)
                                    {
                                        lastTimeXuLyChay = DateTime.UtcNow;
                                        isCoChupAnhKC = true;
                                    }
                                }
                            }
                            if (hieuUngAIs.isVuKhi && StaticPool.isCoVuKhi)
                            {
                                if (DateTime.UtcNow.Subtract(lastTimeXuLyVuKhi).TotalMilliseconds >= hieuUngAIs.timerVuKhi && DateTime.UtcNow.Subtract(lastTimeCoVuKhi).TotalSeconds >= hieuUngAIs.tgKhoaGiua2CBVuKhiLienTiep)
                                {
                                    // dùng chung service với khói cháy: đang có lượt chờ AI thì để lượt sau
                                    if (Volatile.Read(ref khoiChayDangCho) == 0)
                                    {
                                        lastTimeXuLyVuKhi = DateTime.UtcNow;
                                        isCoChupAnhVK = true;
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
                            // Camera bị che: kiểm tra cục bộ trên khung ảnh, không qua AI; cần đủ
                            // soFrameHinhLienTiepXacNhanBiChe khung liên tiếp mới báo.
                            if (hieuUngAIs.isCameraBiChe && StaticPool.isCoCamChe)
                            {
                                if (hieuUngAIs.timerCameraBiChe == 0 || DateTime.UtcNow.Subtract(lastTimeXuLyCamChe).TotalMilliseconds >= hieuUngAIs.timerCameraBiChe)
                                {
                                    lastTimeXuLyCamChe = DateTime.UtcNow;
                                    isCoChupAnhCamChe = true;
                                }
                            }
                            #endregion

                            // Nếu thỏa mãn điều kiện check có sử dụng AI và thời gian chụp sẽ thực hiện chụp ảnh để đưa vào xử lý AI
                            if (isCoChupAnhKM || isCoChupAnhDD || isCoChupAnhKC || isCoChupAnhBS || isCoChupAnhVungCam || isCoChupAnhDanhNhau || isCoChupAnhNga || isCoChupAnhRoiDi || isCoChupAnhVK || isCoChupAnhPar || isCoChupAnhCamChe)
                            {
                                // create image folder
                                string imageFolder = ImageService.CreateImageFolder("Cam" + currentCamera.ID, hieuUngAIs.storageFolder);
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
                                        bool checkLuuAnhTC = LuuKhungHinh(AppState.configs.cameras[hieuUngAIs.indexCamToanCanh], anhTC);
                                        if (checkLuuAnhTC)
                                        {
                                            fileChoXoa.fileanhTC = anhTC;
                                        }
                                        else anhTC = "";
                                    }

                                    st.Stop();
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

                                        await RunAiIfIdleAsync("face", () => NhanDangKhuonMat(anhChupYeuCauNDKM));
                                    }
                                    #endregion

                                    #region khói cháy, vũ khí
                                    // gửi trước AI biển số / người: đánh dấu pendingFireFrame rồi thì hai AI đó không xóa được ảnh
                                    if (isCoChupAnhKC || isCoChupAnhVK)
                                    {
                                        fileChoXoa.isCoNDChay = true;
                                        Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                        Rectangle[] cacVung;
                                        if (isCoChupAnhKC && hieuUngAIs.chiaNhoKhungHinh)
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
                                            || isCoChupAnhRoiDi || isCoChupAnhNga || isCoChupAnhDanhNhau || isCoChupAnhPar || isCoChupAnhCamChe);
                                        GuiNhanDangKhoiChay(anhGoc, ngayGio, cacVung, isCoChupAnhKC && hieuUngAIs.reCheck, hieuUngAIs.gioiHan, chiCoKhoiChay, isCoChupAnhKC, isCoChupAnhVK);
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

                                        if (currentCamera.GetLPRRectangles() != null)
                                        {
                                            if (currentCamera.GetLPRRectangles().Length > 0)
                                            {
                                                recGioiHan = currentCamera.GetLPRRectangles()[0];
                                            }
                                        }

                                        // như khói cháy: ảnh dùng chung với AI khác thì không xóa sớm, để worker dọn file (chừa ảnh có sự kiện)
                                        bool plateOnly = !(isCoChupAnhKM || isCoChupAnhKC || isCoChupAnhVK || isCoChupAnhVungCam || isCoChupAnhDD
                                            || isCoChupAnhRoiDi || isCoChupAnhNga || isCoChupAnhDanhNhau || isCoChupAnhPar || isCoChupAnhCamChe);
#pragma warning disable CS4014 // AI chạy nền có chủ đích: chụp tiếp lượt sau, không chờ kết quả
                                        _ = RunAiIfIdleAsync("plate", () => NhanDangBienSo(anhChupYeuCauNDBS, recGioiHan, plateOnly));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    #region ndnguoi
                                    if (isCoChupAnhDD || isCoChupAnhVungCam || isCoChupAnhRoiDi)
                                    {
                                        fileChoXoa.isCoNDVungCam = isCoChupAnhVungCam;
                                        fileChoXoa.isCoNDDamDong = isCoChupAnhDD;
                                        Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);
                                        if (currentCamera.GetLPRRectangles() != null)
                                        {
                                            if (currentCamera.GetLPRRectangles().Length > 0)
                                            {
                                                recGioiHan = currentCamera.GetLPRRectangles()[0];
                                            }
                                        }

                                        bool personOnly = !(isCoChupAnhKM || isCoChupAnhBS || isCoChupAnhKC || isCoChupAnhVK
                                            || isCoChupAnhNga || isCoChupAnhDanhNhau || isCoChupAnhPar || isCoChupAnhCamChe);
#pragma warning disable CS4014 // AI chạy nền có chủ đích: chụp tiếp lượt sau, không chờ kết quả
                                        _ = RunAiIfIdleAsync("person", () => NhanDangAINguoi(isCoChupAnhVungCam, isCoChupAnhDD, isCoChupAnhRoiDi, anhGoc, ngayGio, recGioiHan, personOnly));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    #region nhận dạng người (PAR)
                                    if (isCoChupAnhPar)
                                    {
                                        Rectangle recGioiHanPar = new Rectangle(0, 0, 0, 0);
                                        if (hieuUngAIs.PARRegions != null && hieuUngAIs.PARRegions.Count > 0
                                            && hieuUngAIs.PARRegions[0].regions != null && hieuUngAIs.PARRegions[0].regions.Count > 0)
                                        {
                                            // Vùng PAR là polygon: lấy bounding box của vùng đầu tiên làm rec_gh
                                            // để AI giới hạn vùng quét (giống recGioiHan của biển số).
                                            var pts = hieuUngAIs.PARRegions[0].regions;
                                            int minX = pts.Min(p => p.x), minY = pts.Min(p => p.y);
                                            recGioiHanPar = new Rectangle(minX, minY,
                                                pts.Max(p => p.x) - minX, pts.Max(p => p.y) - minY);
                                        }
                                        bool parOnly = !(isCoChupAnhKM || isCoChupAnhBS || isCoChupAnhKC || isCoChupAnhVK
                                            || isCoChupAnhVungCam || isCoChupAnhDD || isCoChupAnhRoiDi
                                            || isCoChupAnhNga || isCoChupAnhDanhNhau || isCoChupAnhCamChe);
#pragma warning disable CS4014 // AI chạy nền có chủ đích: chụp tiếp lượt sau, không chờ kết quả
                                        _ = RunAiIfIdleAsync("par", () => NhanDangPar(anhGoc, ngayGio, recGioiHanPar, parOnly));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    #region cảnh báo camera bị che (kiểm tra cục bộ)
                                    if (isCoChupAnhCamChe)
                                        await KiemTraCamChe(anhGoc, ngayGio);
                                    #endregion

                                    #region nhận dạng ngã
                                    if (isCoChupAnhNga)
                                    {
                                        fileChoXoa.isCoNDNga = true;
                                        Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                        if (hieuUngAIs.thuatToanNga == 0)
#pragma warning disable CS4014 // AI chạy nền có chủ đích: chụp tiếp lượt sau, không chờ kết quả
                                            _ = RunAiIfIdleAsync("fall", () => nhanDangNga(anhGoc, ngayGio, recGioiHan));
#pragma warning restore CS4014
                                        else if (hieuUngAIs.thuatToanNga == 1)
#pragma warning disable CS4014 // AI chạy nền có chủ đích: chụp tiếp lượt sau, không chờ kết quả
                                            _ = RunAiIfIdleAsync("fall", () => nhanDangNga_Nguoi_Only(anhGoc, ngayGio, recGioiHan));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    // Ở chế độ bình thường, mặc định file ảnh chụp sẽ được xóa đi
                                    // Ở chế độ test, sẽ không xóa ảnh file ảnh chụp sẽ được lưu lại
                                    // isTestKhongXoaAnh = false  ===> nghĩa là có thêm ảnh vào hàng đợi để xóa
                                    // isTestKhongXoaAnh =  true  ===> nghĩa là ko thêm ảnh vào để xóa
                                    if (!AppState.configs.isTestKhongXoaAnh)
                                    {
                                        // danh sách quá dài (worker dọn bị chậm): dọn bớt các ảnh đã đủ tuổi thay vì bỏ rơi cả danh sách
                                        if (listFileChoXoas.Count > 1000)
                                        {
                                            DonFileChoXoa(10);
                                        }
                                        listFileChoXoas.TryAdd(fileChoXoa, DateTime.Now);
                                    }
                                }
                                else
                                {
                                    // Lưu ảnh không thành công
                                    st.Stop();
                                    AppLog.Add(LogType.Debug, LogModule.Camera, "Chụp ảnh thất bại", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, elapsedMs = st.ElapsedMilliseconds, capturedAt = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
                                    st.Restart();
                                }
                            }
                        }
                    }

                    st.Stop();
                    if(AppState.configs.thoigianStartPhanMem.AddMinutes(2) < DateTime.Now && AppState.configs.gioiHanTongThoiGianNhanDang > 2000 && st.ElapsedMilliseconds > AppState.configs.gioiHanTongThoiGianNhanDang)
                    {
                        ////StaticPool.prepareToRestartOrShutdown = true;
                        ////StaticPool.isRestartAppByError = true;
                        AppLog.Add(LogType.Info, LogModule.Camera, "Khởi động lại camera vì tổng thời gian nhận dạng vượt giới hạn", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, elapsedMs = st.ElapsedMilliseconds, limit = AppState.configs.gioiHanTongThoiGianNhanDang });
                        AppState.configs.thoigianTamHoanXuLy = DateTime.Now.AddSeconds(10);
                    }
                    else
                        AppLog.Add(LogType.Debug, LogModule.Camera, "Xử lý xong lượt chụp", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, elapsedMs = st.ElapsedMilliseconds });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi ChupAnh", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion

        #region thông tin chuyển động ở chân ô camera
        private bool showMotionInfo = true;
        private bool arrangingInfoLabels;

        private void ShowMotionInfo(bool show)
        {
            showMotionInfo = show;
            ArrangeInfoLabels();
        }

        private void infoLabel_TextChanged(object sender, EventArgs e)
        {
            ArrangeInfoLabels();
        }

        private void pnlInfoText_Layout(object sender, LayoutEventArgs e)
        {
            ArrangeInfoLabels();
        }

        // DT và M nằm trong pnlInfoText nên không đè lên các nút; thiếu chỗ thì ẩn DT trước để còn thấy M
        private void ArrangeInfoLabels()
        {
            if (arrangingInfoLabels) return;
            arrangingInfoLabels = true;
            try
            {
                int left = TextRenderer.MeasureText(labelCameraName.Text, labelCameraName.Font).Width;
                int dtWidth = labelDetectionTime1.PreferredWidth + 2;
                bool showDt = showMotionInfo && left + dtWidth + lblMotionLevel1.PreferredWidth <= pnlInfoText.ClientSize.Width;

                labelDetectionTime1.Visible = showDt;
                lblMotionLevel1.Visible = showMotionInfo;
                labelDetectionTime1.Left = left;
                lblMotionLevel1.Left = showDt ? left + dtWidth : left;
            }
            finally
            {
                arrangingInfoLabels = false;
            }
        }
        #endregion

        private void btnImageSetting_Click(object sender, EventArgs e)
        {
            if (AccessManager.currentUser != null)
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
                        // tích/bỏ tích "lấy luồng qua web" chỉ có tác dụng khi khởi động lại luồng,
                        // nên khởi động lại ngay thay vì chờ lần bật camera tiếp theo.
                        // Dựa vào Enable chứ không phải IsRunning: camera lỗi/mất kết nối thì IsRunning
                        // có thể đang false, nếu kiểm tra như vậy thì Lưu xong vẫn không lên video.
                        if (currentCamera.Enable)
                        {
                            try
                            {
                                Stop();
                                Start();
                            }
                            catch (Exception ex)
                            {
                                AppLog.Add(LogType.Error, LogModule.Camera, "Khởi động lại camera sau khi đổi cấu hình lỗi", ex, new { cameraId = currentCamera.ID });
                            }
                        }
                        UpdateTileButtons(AccessManager.currentUser != null);
                        DongBoMaDiemGS();
                        selected_ai = get_selected_ai_description(hieuUngAIs);
                        labelCameraName.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]";

                        if (hieuUngAIs.isVungCam && StaticPool.isCoVungCam)
                        {
                            AppState.configs.isCoDD = true;
                            currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungCam;
                        }
                        else if (hieuUngAIs.isChay && StaticPool.isCoKhoiChay)
                        {
                            ///AppState.configs.isCoDD = true;
                            currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungChay;
                        }
                        else if (hieuUngAIs.isDacTrungNguoi && StaticPool.isCoNguoiPar)
                        {
                            currentCamera.MotionPolygonPoints = ParPolygonPoints(hieuUngAIs);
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

                        pnlInfoText.SafeInvoke(d => ShowMotionInfo(currentCamera.CaptureMode == 1));

                        StartAnalyze();
                    }

                    panelCamera.Controls.Clear();
                    if (currentCamera.EnableDualStream)
                    {
                        if (currentCamera.videoSourcePlayer != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);
                            ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                            this.panelCamera.Controls.Add((Control)currentCamera.videoSourcePlayer);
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

        #region thêm nhanh biển số / khuôn mặt
        // camera chưa thiết lập AI (GPS trống) thì không xử lý gì, dù giá trị mặc định của HieuUngAI là bật
        private bool CoThemNhanhBienSo { get { return Edition.HasPlate && currentCamera != null && !string.IsNullOrEmpty(currentCamera.GPS) && hieuUngAIs.isNDBienSo; } }
        private bool CoThemNhanhKhuonMat { get { return currentCamera != null && !string.IsNullOrEmpty(currentCamera.GPS) && hieuUngAIs.isNDKhuonMat; } }

        /// <summary>Hai nút ở chân ô camera chỉ hiện khi đã đăng nhập; nút thêm nhanh còn cần camera bật chức năng thêm được.</summary>
        public void UpdateTileButtons(bool loggedIn)
        {
            btnImageSetting.Visible = loggedIn;
            btnQuickAdd.Visible = pnlButtonGap.Visible = loggedIn && (CoThemNhanhBienSo || CoThemNhanhKhuonMat);
            tipInfo.SetToolTip(btnQuickAdd, StaticPool.language != "en-US" ? "Thêm nhanh từ camera" : "Quick add from camera");
        }

        // cùng thông số với NhanDangBienSo (lúc camera tự nhận dạng) để kết quả giống nhau
        private PlateRequestOptions ThongSoNhanDangBienSo()
        {
            Rectangle[] vung = currentCamera.GetLPRRectangles();
            return new PlateRequestOptions
            {
                PortOffset = hieuUngAIs.isChayAiBS2 ? 1 : 0,
                ApiIndex = apiIndex,
                Region = vung != null && vung.Length > 0 ? vung[0] : Rectangle.Empty,
                MinPlateWidth = currentCamera.MinPlateWidth,
                MaxPlateWidth = currentCamera.MaxPlateWidth,
                MinPlateHeight = currentCamera.MinPlateHeight,
                MaxPlateHeight = currentCamera.MaxPlateHeight,
            };
        }

        private void btnQuickAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser == null || !AccessManager.currentUser.Has("employee.create"))
                {
                    bool en = StaticPool.language == "en-US";
                    MessageBox.Show(AccessManager.currentUser == null
                        ? (en ? "You are not logged in yet" : "Bạn chưa đăng nhập")
                        : (en ? "Your account is not authorized to do this" : "Tài khoản của bạn không được quyền thao tác này"),
                        StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // cấu hình có thể được nạp lại (camera dựng lại) khi cửa sổ đang mở: lúc đó chụp trả false
                Func<string, bool> chup = duongDan => !IsDisposed && !prepareToStop && currentCamera.videoSourcePlayer != null
                    && LuuKhungHinh(currentCamera, duongDan);
                using (var frm = new QuickAddForm("CAM" + (indexCamera + 1), chup, CoThemNhanhBienSo, CoThemNhanhKhuonMat, ThongSoNhanDangBienSo()))
                    frm.ShowDialog(FindForm());
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi thêm nhanh từ camera", ex, new { cameraId = currentCamera.ID });
            }
        }
        #endregion

        private void ucCamera_Load(object sender, EventArgs e)
        {
        }
    }
}
