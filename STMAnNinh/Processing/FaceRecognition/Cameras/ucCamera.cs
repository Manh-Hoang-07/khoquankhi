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
    // Event NhanDangDanhNhauCompleteEvent Ä‘Ã£ bá»: khÃ´ng ai subscribe, khÃ´ng ai raise (kiá»ƒu dÃ¡ng nhau chÆ°a cÃ³ kÃªnh Ä‘áº©y vá» MainForm).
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

        /// <summary>Äá»c cáº¥u hÃ¬nh AI tá»« JSON; GPS rá»—ng/null/sai Ä‘á»‹nh dáº¡ng thÃ¬ tráº£ vá» cáº¥u hÃ¬nh máº·c Ä‘á»‹nh (khÃ´ng bao giá» null).</summary>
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

        private string tenCameras = "ChÆ°a thiáº¿t láº­p";
        private DiemGS currentDiemGS = new DiemGS();

        /// <summary>MÃ£ Ä‘iá»ƒm giÃ¡m sÃ¡t ghi vÃ o sá»± kiá»‡n (point_code) láº¥y tá»« Ä‘iá»ƒm giÃ¡m sÃ¡t Ä‘Ã£ gÃ¡n cho camera; Ã´ "mÃ£ Ä‘iá»ƒm GS" trong cÃ i Ä‘áº·t áº£nh Ä‘Ã£ áº©n nÃªn giÃ¡ trá»‹ lÆ°u á»Ÿ Ä‘Ã³ thÆ°á»ng lÃ  0/-1.</summary>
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
        // áº£nh gá»‘c Ä‘Ã£ lÆ°u sá»± kiá»‡n khÃ³i chÃ¡y / vÅ© khÃ­ (original_image_file trá» tá»›i)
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
            // camera cháº¡y láº¡i sau khi Ä‘Ã£ Ä‘Äƒng nháº­p, hoáº·c khÃ´ng má»Ÿ Ä‘Æ°á»£c, váº«n pháº£i hiá»‡n Ä‘Ãºng nÃºt
            UpdateTileButtons(AccessManager.currentUser != null);
        }

        // VÃ¹ng PAR lÃ  polygon (List<Point_xy>); MotionPolygonPoints cáº§n List<Point>.
        // KhÃ´ng cÃ³ vÃ¹ng hoáº·c chÆ°a Ä‘á»§ 2 Ä‘iá»ƒm thÃ¬ tráº£ null Ä‘á»ƒ VeNhanhOCamera khÃ´ng váº½.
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
        /// <summary>MÃ´ táº£ lá»—i cá»§a láº§n Start() gáº§n nháº¥t, null náº¿u khÃ´ng cÃ³ lá»—i.</summary>
        public string LoiKhoiDong { get; private set; }
        private Label lblLoiKhoiDong;

        public static string MoTaLoiCamera(Exception ex)
        {
            var com = ex as System.Runtime.InteropServices.COMException;
            if (com != null && com.ErrorCode == unchecked((int)0x80040154)) // REGDB_E_CLASSNOTREG
                return "MÃ¡y chÆ°a cÃ i thÆ° viá»‡n phÃ¡t video (ActiveX) cho kiá»ƒu luá»“ng nÃ y. HÃ£y chá»n kiá»ƒu luá»“ng khÃ¡c hoáº·c cÃ i SDK cá»§a camera.";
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
            lblLoiKhoiDong.Text = "KhÃ´ng má»Ÿ Ä‘Æ°á»£c camera\n" + LoiKhoiDong;
            panelCamera.Controls.Add(lblLoiKhoiDong);
            lblLoiKhoiDong.BringToFront();
        }

        // LÃºc camera báº¯t Ä‘áº§u phÃ¡t; nguá»“n lÃ  file video thÃ¬ dÃ¹ng Ä‘á»ƒ biáº¿t lÃºc phÃ¡t hiá»‡n file Ä‘ang phÃ¡t tá»›i giÃ¢y nÃ o
        private DateTime thoiDiemBatDauPhat = DateTime.Now;

        /// <summary>
        /// Ghi video cáº£nh bÃ¡o ra <paramref name="output"/> (khÃ´ng cháº·n). Camera tháº­t: ghi luá»“ng "Link ghi hÃ¬nh" tá»« lÃºc nÃ y.
        /// Camera nguá»“n lÃ  file video: cáº¯t Ä‘oáº¡n file Ä‘ang phÃ¡t táº¡i <paramref name="eventTime"/>.
        /// "Link ghi hÃ¬nh" Ä‘á»ƒ trá»‘ng thÃ¬ láº¥y theo nguá»“n camera (<see cref="DefaultRecordingLink"/>).
        /// Cáº£nh bÃ¡o dá»“n dáº­p, camera máº¥t káº¿t ná»‘i...: xem <see cref="STM_AnNinh.Core.Video.AlertVideoRecorder"/>.
        /// </summary>
        private readonly object videoLock = new object();
        private DateTime videoEventTime = DateTime.MinValue;    // má»‘c cá»§a láº§n ghi video gáº§n nháº¥t
        private string videoOutput;                             // file video cá»§a láº§n ghi Ä‘Ã³

        private void GhiVideoCanhBao(string output, DateTime eventTime)
        {
            // Táº¯t ghi video thÃ¬ dá»«ng ngay, khÃ´ng gá»i ffmpeg / khÃ´ng chá» chÃ©p file
            if (hieuUngAIs == null || !hieuUngAIs.isGhiVideo)
                return;
            // Má»™t khung hÃ¬nh cÃ³ nhiá»u Ä‘á»‘i tÆ°á»£ng thÃ¬ ra nhiá»u sá»± kiá»‡n cÃ¹ng má»‘c thá»i gian: ghi video má»™t láº§n rá»“i chÃ©p cho cÃ¡c sá»± kiá»‡n cÃ²n láº¡i,
            // thay vÃ¬ ghi láº¡i nhiá»u láº§n ra cÃ¡c file giá»‘ng há»‡t nhau (má»—i láº§n vá»›i luá»“ng tháº­t lÃ  má»™t káº¿t ná»‘i ffmpeg riÃªng)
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
                // láº§n ghi Ä‘áº§u khÃ´ng ra file (lá»—i / quÃ¡ háº¡n): tá»± ghi
            }
            GhiVideoCanhBaoMoi(output, eventTime);
        }

        /// <summary>Chá» file video cá»§a sá»± kiá»‡n cÃ¹ng khung hÃ¬nh ghi xong rá»“i chÃ©p sang <paramref name="output"/>; false náº¿u chá» quÃ¡ háº¡n.</summary>
        private bool ChepVideoDaGhi(string nguon, string output)
        {
            try
            {
                if (File.Exists(output))
                    return true;
                DateTime hetHan = DateTime.UtcNow.AddSeconds(Math.Max(5, Math.Min(120, hieuUngAIs.recordSeconds)) + 90);
                while (DateTime.UtcNow < hetHan)
                {
                    if (File.Exists(nguon))     // file tháº­t chá»‰ xuáº¥t hiá»‡n khi ffmpeg Ä‘Ã£ ghi xong (Ä‘á»•i tÃªn tá»« .tmp)
                    {
                        File.Copy(nguon, output, false);
                        return true;
                    }
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "KhÃ´ng chÃ©p Ä‘Æ°á»£c video cáº£nh bÃ¡o cÃ¹ng khung hÃ¬nh", ex);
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
        /// Link dÃ¹ng khi camera Ä‘á»ƒ trá»‘ng "Link ghi hÃ¬nh": nguá»“n lÃ  file video thÃ¬ chÃ­nh file Ä‘Ã³; camera tháº­t thÃ¬ luá»“ng Ä‘ang xem trá»±c tiáº¿p,
        /// khÃ´ng Ä‘á»c Ä‘Æ°á»£c thÃ¬ nguá»“n rtsp Ä‘Ã£ khai hoáº·c Ä‘Æ°á»ng dáº«n rtsp máº·c Ä‘á»‹nh cá»§a hÃ£ng. "" náº¿u khÃ´ng suy ra Ä‘Æ°á»£c.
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

            // nguá»“n chá»‰ khai IP / tÃªn mÃ¡y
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

        // thÃªm tÃ i khoáº£n cá»§a camera vÃ o link náº¿u link chÆ°a cÃ³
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

                    // láº¥y cÃ¡c setting AI cá»§a camera
                    hieuUngAIs = DocHieuUngAI(currentCamera.GPS);
                    UpdateTileButtons(AccessManager.currentUser != null);

                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.Text = "CAM" + (indexCamera + 1) + " [" + selected_ai + "]";
                    if (hieuUngAIs.isNDKhuonMat)
                        AppState.configs.isCoKM = true;
                    if (hieuUngAIs.isNDBienSo)
                        AppState.configs.isCoBS = true;

                    // hiá»ƒn thá»‹ vÃ¹ng cáº¥m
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
                        // VÃ¹ng PAR (ngÆ°á»i toÃ n thÃ¢n): Æ°u tiÃªn tháº¥p nháº¥t, chá»‰ váº½ khi
                        // khÃ´ng cÃ³ vÃ¹ng cáº¥m / lá»­a / rá»i vá»‹ trÃ­ vÃ  Ä‘Ã£ váº½ vÃ¹ng PAR.
                        currentCamera.MotionPolygonPoints = ParPolygonPoints(hieuUngAIs);
                    }
                    else
                    {
                        currentCamera.MotionPolygonPoints = null;
                    }
                    // start camera
                    currentCamera.CameraError += new CameraErrorEventHandler(camera_CameraError);
                    currentCamera.ShowOverlayFrameRate = true;
                    // Ã´ nhá» á»Ÿ danh sÃ¡ch: váº½ nhanh (ná»™i suy tháº¥p), chá»‰ áº£nh hÆ°á»Ÿng hÃ¬nh hiá»ƒn thá»‹, khÃ´ng áº£nh hÆ°á»Ÿng áº£nh chá»¥p cho AI
                    currentCamera.FastRendering = true;

                    if (currentCamera.LaneLocation != "")
                        tenCameras = currentCamera.LaneLocation;

                    // lay cac thong tin ve diem giam sat
                    // camera chÆ°a gÃ¡n Ä‘iá»ƒm giÃ¡m sÃ¡t -> GetDiemGiamSatByTenDiemGS tráº£ null, cÃ¡c chá»— dÃ¹ng currentDiemGS.* sáº½ lá»—i vÃ  bá»‹ nuá»‘t (khÃ´ng hiá»‡n cáº£nh bÃ¡o)
                    currentDiemGS = MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(tenCameras) ?? new DiemGS();
                    DongBoMaDiemGS();

                    {
                        // chá»‰ khi checkbox qua web Ä‘Æ°á»£c tÃ­ch thÃ¬ Ä‘i qua relay; khÃ´ng tÃ­ch thÃ¬ Start() trá»±c tiáº¿p nhÆ° cÅ©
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i khá»Ÿi Ä‘á»™ng camera", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                            selected_ai += "ÄN,ÄÄ,VC(" + numOfHeadTask + "),";
                        }
                        else
                        {
                            selected_ai += "ÄN,ÄÄ(" + numOfHeadTask + "),";
                        }
                    }
                    if (hieuUngAIs.isVungCam)
                    {
                        selected_ai += "ÄN,VC(" + numOfHeadTask + "),";
                    }
                }
                else
                {
                    if (hieuUngAIs.isDamDong)
                    {
                        if (hieuUngAIs.isVungCam)
                        {
                            selected_ai += "ÄÄ,VC(" + numOfHeadTask + "),";
                        }
                        else
                        {
                            selected_ai += "ÄÄ(" + numOfHeadTask + "),";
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong get_selected_ai_description", ex);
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
                    // Ä‘Ã³ng phiÃªn chuyá»ƒn tiáº¿p trÆ°á»›c, Ä‘á»ƒ trÃ¬nh phÃ¡t khÃ´ng treo chá» dá»¯ liá»‡u tá»« camera
                    KhoiDongCamera.ChuanBiNgat(currentCamera);
                    currentCamera.SignalToStop();
                }
            }
            catch (Exception ex)
            {
                // camera lá»—i khÃ´ng Ä‘Æ°á»£c lÃ m Ä‘á»©t chuá»—i ngáº¯t / lÆ°u / cháº¡y láº¡i cá»§a bÃªn gá»i
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i gá»­i tÃ­n hiá»‡u dá»«ng camera", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                    // Ä‘Ã³ng phiÃªn chuyá»ƒn tiáº¿p trÆ°á»›c khi ngáº¯t luá»“ng
                    KhoiDongCamera.ChuanBiNgat(currentCamera);
                    currentCamera.SignalToStop();
                    currentCamera.Stop();
                    currentCamera.CameraError -= new CameraErrorEventHandler(camera_CameraError);
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i dá»«ng camera", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion

        #region xÃ³a file áº£nh an toÃ n
        // áº¢nh gá»‘c cÃ³ thá»ƒ Ä‘ang Ä‘Æ°á»£c luá»“ng khÃ¡c giá»¯/Ä‘Ã£ á»Ÿ tráº¡ng thÃ¡i chá» xÃ³a -> Windows tráº£ "Access denied".
        // Bá» qua lá»—i nÃ y (file cÃ²n sÃ³t sáº½ Ä‘Æ°á»£c dá»n theo cÆ¡ cháº¿ xÃ³a dá»¯ liá»‡u Ä‘á»‹nh ká»³), khÃ´ng lÃ m há»ng luá»“ng nháº­n dáº¡ng.
        private void XoaFileAnToan(string path)
        {
            try
            {
                // áº£nh dÃ¹ng chung nhiá»u AI: AI khÃ¡c khÃ´ng tháº¥y gÃ¬ cÅ©ng khÃ´ng Ä‘Æ°á»£c xÃ³a áº£nh mÃ  khÃ³i chÃ¡y / vÅ© khÃ­ cÃ²n chá» AI
                // hoáº·c Ä‘Ã£ cÃ³ sá»± kiá»‡n. XÃ©t pendingFireFrame trÆ°á»›c: lÆ°á»£t khÃ³i chÃ¡y Ä‘Ã¡nh dáº¥u sá»± kiá»‡n xong má»›i bá» cá» chá»
                if (!string.IsNullOrEmpty(path) && path != pendingFireFrame && !fireWeaponEventFrames.ContainsKey(path) && File.Exists(path))
                    File.Delete(path);
            }
            catch (UnauthorizedAccessException) { }
            catch (IOException) { }
        }
        #endregion

        #region lÆ°u khung hÃ¬nh
        // SaveCurrentVideoFrame cá»§a thÆ° viá»‡n nÃ©n JPEG ngay trong khÃ³a cá»§a trÃ¬nh phÃ¡t; hÃ m váº½ (trÃªn luá»“ng giao diá»‡n)
        // cÅ©ng chá» khÃ³a Ä‘Ã³ nÃªn cáº£ giao diá»‡n Ä‘á»©ng theo. á»ž Ä‘Ã¢y chá»‰ chÃ©p khung hÃ¬nh trong khÃ³a (vÃ i ms), nÃ©n á»Ÿ ngoÃ i.
        private static bool LuuKhungHinh(Camera camera, string duongDan)
        {
            if (!(camera.videoSourcePlayer is SilverSea.Video.Tools.VideoSourcePlayer))
                return camera.SaveCurrentVideoFrame(duongDan);  // trÃ¬nh phÃ¡t SDK: giá»¯ cÃ¡ch chá»¥p cá»§a thÆ° viá»‡n

            // GetCurrentVideoFrame2 chÃ©p nguyÃªn Ä‘á»‹nh dáº¡ng Ä‘iá»ƒm áº£nh; GetCurrentVideoFrame Ä‘á»•i sang 32 bit ngay trong khÃ³a,
            // vá»›i áº£nh 3K/4K máº¥t 55-90 ms vÃ  luá»“ng giáº£i mÃ£ cá»§a camera pháº£i chá»
            using (Bitmap khung = camera.GetCurrentVideoFrame2())
            {
                if (khung == null)
                    return false;
                khung.Save(duongDan, ImageFormat.Jpeg);
                return true;
            }
        }

        /// <summary>
        /// Dá»n cÃ¡c áº£nh chá»¥p Ä‘Ã£ Ä‘á»§ tuá»•i: áº£nh cÃ³ dá»¯ liá»‡u nháº­n dáº¡ng thÃ¬ giá»¯ láº¡i (chá»‰ bá» cá»), áº£nh khÃ´ng cÃ³ thÃ¬ Ä‘Æ°a vÃ o hÃ ng Ä‘á»£i xÃ³a.
        /// Má»—i má»¥c Ä‘Æ°á»£c "nháº­n" báº±ng TryRemove trÆ°á»›c khi xá»­ lÃ½ nÃªn gá»i tá»« nhiá»u luá»“ng cÅ©ng khÃ´ng xá»­ lÃ½ trÃ¹ng.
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
                // khÃ³i chÃ¡y / biá»ƒn sá»‘ / ngÃ£ cÃ²n chá» AI thÃ¬ chÆ°a xÃ©t, Ä‘á»ƒ lÆ°á»£t dá»n sau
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

        // Má»—i camera chá»‰ má»™t lÆ°á»£t lÆ°u khung hÃ¬nh cÃ¹ng lÃºc: Ä‘Ä©a cháº­m thÃ¬ bá» lÆ°á»£t, khÃ´ng dá»“n tÃ¡c vá»¥ giá»¯ áº£nh lá»›n trong RAM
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
            AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i camera", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, error = errorString });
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
                    if (hieuUngAIs.BatDauVungCam > hieuUngAIs.KetThucVungCam) //Tá»« Ä‘Ãªm tá»›i sÃ¡ng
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
                // báº±ng chá»©ng "camera Ä‘ang hoáº¡t Ä‘á»™ng": cÃ³ lÆ°á»£t chá»¥p theo nhá»‹p timer = cÃ²n nháº­n Ä‘Æ°á»£c hÃ¬nh
                try { STM_AnNinh.Core.Monitoring.MachineHealthTracker.FrameReceived(currentCamera.ID); } catch { }

                // chá»¥p + nÃ©n áº£nh cháº¡y ná»n: cháº¡y trÃªn luá»“ng giao diá»‡n thÃ¬ cháº·n viá»‡c váº½ má»i Ã´ camera (giáº­t hÃ¬nh á»Ÿ danh sÃ¡ch).
                // Cháº¿ Ä‘á»™ chá»¥p theo chuyá»ƒn Ä‘á»™ng (laneAnalyze) cÅ©ng gá»i ChupAnhAsync qua Task.Run nhÆ° váº­y.
                // Timer khÃ´ng chá» lÆ°á»£t trÆ°á»›c xong; giá»›i háº¡n sá»‘ lÆ°á»£t Ä‘ang cháº¡y (ChayLuotChup) Ä‘á»ƒ AI cháº­m khÃ´ng lÃ m dá»“n hÃ ng nghÃ¬n task
                ChayLuotChup();

                // cáº­p nháº­t sá»‘ task Ä‘ang xá»­ lÃ½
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
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong backgroundWorkerMotion1_DoWork", ex);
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
        private int khoiChayDangCho;    // 1 = camera Ä‘ang cÃ³ má»™t lÆ°á»£t khÃ³i chÃ¡y chá» AI tráº£ lá»i
        private DateTime lastTimeCoChay = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeXuLyVuKhi = DateTime.UtcNow;
        private DateTime lastTimeCoVuKhi = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeCanhBaoKhauTrangKinhRam = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeXuLyNga = DateTime.UtcNow;
        private DateTime lastTimeXuLyRoiDi = DateTime.UtcNow;
        private DateTime lastTimeXuLyPar = DateTime.UtcNow;
        private DateTime lastTimeXuLyCamChe = DateTime.UtcNow;

        /// <summary>Sá»‘ lÆ°á»£t chá»¥p + nháº­n dáº¡ng tá»‘i Ä‘a Ä‘ang cháº¡y cÃ¹ng lÃºc cá»§a má»™t camera (giá»‘ng SoTaskAIToiDa báº£n tham kháº£o).</summary>
        private const int SoLuotChupToiDa = 4;
        private int soLuotChupDangChay;
        private long soLuotChupBoQua;

        /// <summary>Cháº¡y má»™t lÆ°á»£t chá»¥p trÃªn luá»“ng ná»n; Ä‘Ã£ Ä‘á»§ SoLuotChupToiDa lÆ°á»£t chÆ°a xong (AI pháº£n há»“i cháº­m) thÃ¬ bá» lÆ°á»£t nÃ y.</summary>
        private void ChayLuotChup()
        {
            if (Interlocked.Increment(ref soLuotChupDangChay) > SoLuotChupToiDa)
            {
                Interlocked.Decrement(ref soLuotChupDangChay);
                long n = Interlocked.Increment(ref soLuotChupBoQua);
                if (n == 1 || n % 200 == 0)
                    AppLog.Add(LogType.Debug, LogModule.Camera, "Bá» lÆ°á»£t chá»¥p vÃ¬ cÃ¡c lÆ°á»£t trÆ°á»›c chÆ°a xá»­ lÃ½ xong", data: new { cameraId = currentCamera.ID, skipped = n, limit = SoLuotChupToiDa });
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
                            #region Kiá»ƒm tra xem camera Ä‘ang Ä‘Æ°á»£c chá»n sá»­ dá»¥ng AI nÃ o vÃ  check thá»i gian chá»¥p gáº§n nháº¥t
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

                            // PAR (ngÆ°á»i toÃ n thÃ¢n): AI riÃªng, riÃªng vá»›i khuÃ´n máº·t vÃ  biá»ƒn sá»‘.
                            // PersonDetection=false trong features.json thÃ¬ táº¯t cáº£ mÃ¡y.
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
                                    // camera Ä‘ang cÃ³ lÆ°á»£t khÃ³i chÃ¡y chá» AI thÃ¬ bá» lÆ°á»£t nÃ y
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
                                    // dÃ¹ng chung service vá»›i khÃ³i chÃ¡y: Ä‘ang cÃ³ lÆ°á»£t chá» AI thÃ¬ Ä‘á»ƒ lÆ°á»£t sau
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
                            // Camera bá»‹ che: kiá»ƒm tra cá»¥c bá»™ trÃªn khung áº£nh, khÃ´ng qua AI; cáº§n Ä‘á»§
                            // soFrameHinhLienTiepXacNhanBiChe khung liÃªn tiáº¿p má»›i bÃ¡o.
                            if (hieuUngAIs.isCameraBiChe && StaticPool.isCoCamChe)
                            {
                                if (hieuUngAIs.timerCameraBiChe == 0 || DateTime.UtcNow.Subtract(lastTimeXuLyCamChe).TotalMilliseconds >= hieuUngAIs.timerCameraBiChe)
                                {
                                    lastTimeXuLyCamChe = DateTime.UtcNow;
                                    isCoChupAnhCamChe = true;
                                }
                            }
                            #endregion

                            // Náº¿u thá»a mÃ£n Ä‘iá»u kiá»‡n check cÃ³ sá»­ dá»¥ng AI vÃ  thá»i gian chá»¥p sáº½ thá»±c hiá»‡n chá»¥p áº£nh Ä‘á»ƒ Ä‘Æ°a vÃ o xá»­ lÃ½ AI
                            if (isCoChupAnhKM || isCoChupAnhDD || isCoChupAnhKC || isCoChupAnhBS || isCoChupAnhVungCam || isCoChupAnhDanhNhau || isCoChupAnhNga || isCoChupAnhRoiDi || isCoChupAnhVK || isCoChupAnhPar || isCoChupAnhCamChe)
                            {
                                // create image folder
                                string imageFolder = ImageService.CreateImageFolder("Cam" + currentCamera.ID, hieuUngAIs.storageFolder);
                                string anhGoc = imageFolder + "\\" + ngayGio.ToString("HHmmss_fff") + "_Cam" + currentCamera.ID.ToString() + "_View100ID_" + currentCamera.Chanel.ToString() + "_" + hieuUngAIs.maSoDiemGS.ToString() + "_" + hieuUngAIs.maSoHuongGS.ToString() + "BBAI.jpg";
                                if (System.Windows.Forms.Application.ProductName.ToUpper().Contains("KM"))
                                {
                                    anhGoc = imageFolder + "\\" + ngayGio.ToString("HHmmss_fff") + "_KM_Cam" + currentCamera.ID.ToString() + "_View100ID_" + currentCamera.Chanel.ToString() + "_" + hieuUngAIs.maSoDiemGS.ToString() + "_" + hieuUngAIs.maSoHuongGS.ToString() + "BBAI.jpg";
                                }

                                // Capture áº£nh tá»« video Ä‘á»ƒ chá» nháº­n dáº¡ng AI
                                bool checkLuuAnhGoc = false;
                                if (currentCamera.FPS >= 1)
                                    checkLuuAnhGoc = LuuKhungHinhCuaCamera(anhGoc);

                                if (checkLuuAnhGoc)
                                {
                                    FileChoXoa fileChoXoa = new FileChoXoa();
                                    fileChoXoa.fileanh = anhGoc;
                                    string anhTC = "";
                                    //Kiá»ƒm tra cÃ³ camera toÃ n cáº£nh thÃ¬ chá»¥p thÃªm camera toÃ n cáº£nh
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

                                    #region khÃ³i chÃ¡y, vÅ© khÃ­
                                    // gá»­i trÆ°á»›c AI biá»ƒn sá»‘ / ngÆ°á»i: Ä‘Ã¡nh dáº¥u pendingFireFrame rá»“i thÃ¬ hai AI Ä‘Ã³ khÃ´ng xÃ³a Ä‘Æ°á»£c áº£nh
                                    if (isCoChupAnhKC || isCoChupAnhVK)
                                    {
                                        fileChoXoa.isCoNDChay = true;
                                        Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                        Rectangle[] cacVung;
                                        if (isCoChupAnhKC && hieuUngAIs.chiaNhoKhungHinh)
                                        {
                                            // chá»‰ Ä‘á»c pháº§n Ä‘áº§u file láº¥y kÃ­ch thÆ°á»›c, khÃ´ng giáº£i mÃ£ cáº£ áº£nh
                                            using (var luong = new FileStream(anhGoc, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                                            using (Image image = Image.FromStream(luong, false, false))
                                            {
                                                // Láº¥y thÃ´ng sá»‘ width vÃ  height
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
                                        // áº£nh gá»‘c dÃ¹ng chung vá»›i AI khÃ¡c thÃ¬ khÃ´ng xÃ³a sá»›m (AI kia cÃ²n Ä‘á»c), Ä‘á»ƒ worker dá»n file xá»­ lÃ½ sau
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

                                        // nhÆ° khÃ³i chÃ¡y: áº£nh dÃ¹ng chung vá»›i AI khÃ¡c thÃ¬ khÃ´ng xÃ³a sá»›m, Ä‘á»ƒ worker dá»n file (chá»«a áº£nh cÃ³ sá»± kiá»‡n)
                                        bool plateOnly = !(isCoChupAnhKM || isCoChupAnhKC || isCoChupAnhVK || isCoChupAnhVungCam || isCoChupAnhDD
                                            || isCoChupAnhRoiDi || isCoChupAnhNga || isCoChupAnhDanhNhau || isCoChupAnhPar || isCoChupAnhCamChe);
#pragma warning disable CS4014 // AI cháº¡y ná»n cÃ³ chá»§ Ä‘Ã­ch: chá»¥p tiáº¿p lÆ°á»£t sau, khÃ´ng chá» káº¿t quáº£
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
#pragma warning disable CS4014 // AI cháº¡y ná»n cÃ³ chá»§ Ä‘Ã­ch: chá»¥p tiáº¿p lÆ°á»£t sau, khÃ´ng chá» káº¿t quáº£
                                        _ = RunAiIfIdleAsync("person", () => NhanDangAINguoi(isCoChupAnhVungCam, isCoChupAnhDD, isCoChupAnhRoiDi, anhGoc, ngayGio, recGioiHan, personOnly));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    #region nháº­n dáº¡ng ngÆ°á»i (PAR)
                                    if (isCoChupAnhPar)
                                    {
                                        Rectangle recGioiHanPar = new Rectangle(0, 0, 0, 0);
                                        if (hieuUngAIs.PARRegions != null && hieuUngAIs.PARRegions.Count > 0
                                            && hieuUngAIs.PARRegions[0].regions != null && hieuUngAIs.PARRegions[0].regions.Count > 0)
                                        {
                                            // VÃ¹ng PAR lÃ  polygon: láº¥y bounding box cá»§a vÃ¹ng Ä‘áº§u tiÃªn lÃ m rec_gh
                                            // Ä‘á»ƒ AI giá»›i háº¡n vÃ¹ng quÃ©t (giá»‘ng recGioiHan cá»§a biá»ƒn sá»‘).
                                            var pts = hieuUngAIs.PARRegions[0].regions;
                                            int minX = pts.Min(p => p.x), minY = pts.Min(p => p.y);
                                            recGioiHanPar = new Rectangle(minX, minY,
                                                pts.Max(p => p.x) - minX, pts.Max(p => p.y) - minY);
                                        }
                                        bool parOnly = !(isCoChupAnhKM || isCoChupAnhBS || isCoChupAnhKC || isCoChupAnhVK
                                            || isCoChupAnhVungCam || isCoChupAnhDD || isCoChupAnhRoiDi
                                            || isCoChupAnhNga || isCoChupAnhDanhNhau || isCoChupAnhCamChe);
#pragma warning disable CS4014 // AI cháº¡y ná»n cÃ³ chá»§ Ä‘Ã­ch: chá»¥p tiáº¿p lÆ°á»£t sau, khÃ´ng chá» káº¿t quáº£
                                        _ = RunAiIfIdleAsync("par", () => NhanDangPar(anhGoc, ngayGio, recGioiHanPar, parOnly));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    #region cáº£nh bÃ¡o camera bá»‹ che (kiá»ƒm tra cá»¥c bá»™)
                                    if (isCoChupAnhCamChe)
                                        await KiemTraCamChe(anhGoc, ngayGio);
                                    #endregion

                                    #region nháº­n dáº¡ng ngÃ£
                                    if (isCoChupAnhNga)
                                    {
                                        fileChoXoa.isCoNDNga = true;
                                        Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                        if (hieuUngAIs.thuatToanNga == 0)
#pragma warning disable CS4014 // AI cháº¡y ná»n cÃ³ chá»§ Ä‘Ã­ch: chá»¥p tiáº¿p lÆ°á»£t sau, khÃ´ng chá» káº¿t quáº£
                                            _ = RunAiIfIdleAsync("fall", () => nhanDangNga(anhGoc, ngayGio, recGioiHan));
#pragma warning restore CS4014
                                        else if (hieuUngAIs.thuatToanNga == 1)
#pragma warning disable CS4014 // AI cháº¡y ná»n cÃ³ chá»§ Ä‘Ã­ch: chá»¥p tiáº¿p lÆ°á»£t sau, khÃ´ng chá» káº¿t quáº£
                                            _ = RunAiIfIdleAsync("fall", () => nhanDangNga_Nguoi_Only(anhGoc, ngayGio, recGioiHan));
#pragma warning restore CS4014
                                    }
                                    #endregion

                                    // á»ž cháº¿ Ä‘á»™ bÃ¬nh thÆ°á»ng, máº·c Ä‘á»‹nh file áº£nh chá»¥p sáº½ Ä‘Æ°á»£c xÃ³a Ä‘i
                                    // á»ž cháº¿ Ä‘á»™ test, sáº½ khÃ´ng xÃ³a áº£nh file áº£nh chá»¥p sáº½ Ä‘Æ°á»£c lÆ°u láº¡i
                                    // isTestKhongXoaAnh = false  ===> nghÄ©a lÃ  cÃ³ thÃªm áº£nh vÃ o hÃ ng Ä‘á»£i Ä‘á»ƒ xÃ³a
                                    // isTestKhongXoaAnh =  true  ===> nghÄ©a lÃ  ko thÃªm áº£nh vÃ o Ä‘á»ƒ xÃ³a
                                    if (!AppState.configs.isTestKhongXoaAnh)
                                    {
                                        // danh sÃ¡ch quÃ¡ dÃ i (worker dá»n bá»‹ cháº­m): dá»n bá»›t cÃ¡c áº£nh Ä‘Ã£ Ä‘á»§ tuá»•i thay vÃ¬ bá» rÆ¡i cáº£ danh sÃ¡ch
                                        if (listFileChoXoas.Count > 1000)
                                        {
                                            DonFileChoXoa(10);
                                        }
                                        listFileChoXoas.TryAdd(fileChoXoa, DateTime.Now);
                                    }
                                }
                                else
                                {
                                    // LÆ°u áº£nh khÃ´ng thÃ nh cÃ´ng
                                    st.Stop();
                                    AppLog.Add(LogType.Debug, LogModule.Camera, "Chá»¥p áº£nh tháº¥t báº¡i", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, elapsedMs = st.ElapsedMilliseconds, capturedAt = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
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
                        AppLog.Add(LogType.Info, LogModule.Camera, "Khá»Ÿi Ä‘á»™ng láº¡i camera vÃ¬ tá»•ng thá»i gian nháº­n dáº¡ng vÆ°á»£t giá»›i háº¡n", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, elapsedMs = st.ElapsedMilliseconds, limit = AppState.configs.gioiHanTongThoiGianNhanDang });
                        AppState.configs.thoigianTamHoanXuLy = DateTime.Now.AddSeconds(10);
                    }
                    else
                        AppLog.Add(LogType.Debug, LogModule.Camera, "Xá»­ lÃ½ xong lÆ°á»£t chá»¥p", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, elapsedMs = st.ElapsedMilliseconds });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i ChupAnh", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion

        #region thÃ´ng tin chuyá»ƒn Ä‘á»™ng á»Ÿ chÃ¢n Ã´ camera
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

        // DT vÃ  M náº±m trong pnlInfoText nÃªn khÃ´ng Ä‘Ã¨ lÃªn cÃ¡c nÃºt; thiáº¿u chá»— thÃ¬ áº©n DT trÆ°á»›c Ä‘á»ƒ cÃ²n tháº¥y M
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

                        // láº¥y cÃ¡c setting AI cá»§a camera
                        hieuUngAIs = DocHieuUngAI(currentCamera.GPS);
                        // tÃ­ch/bá» tÃ­ch "láº¥y luá»“ng qua web" chá»‰ cÃ³ tÃ¡c dá»¥ng khi khá»Ÿi Ä‘á»™ng láº¡i luá»“ng,
                        // nÃªn khá»Ÿi Ä‘á»™ng láº¡i ngay thay vÃ¬ chá» láº§n báº­t camera tiáº¿p theo.
                        // Dá»±a vÃ o Enable chá»© khÃ´ng pháº£i IsRunning: camera lá»—i/máº¥t káº¿t ná»‘i thÃ¬ IsRunning
                        // cÃ³ thá»ƒ Ä‘ang false, náº¿u kiá»ƒm tra nhÆ° váº­y thÃ¬ LÆ°u xong váº«n khÃ´ng lÃªn video.
                        if (currentCamera.Enable)
                        {
                            try
                            {
                                Stop();
                                Start();
                            }
                            catch (Exception ex)
                            {
                                AppLog.Add(LogType.Error, LogModule.Camera, "Khá»Ÿi Ä‘á»™ng láº¡i camera sau khi Ä‘á»•i cáº¥u hÃ¬nh lá»—i", ex, new { cameraId = currentCamera.ID });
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

        #region thÃªm nhanh biá»ƒn sá»‘ / khuÃ´n máº·t
        // camera chÆ°a thiáº¿t láº­p AI (GPS trá»‘ng) thÃ¬ khÃ´ng xá»­ lÃ½ gÃ¬, dÃ¹ giÃ¡ trá»‹ máº·c Ä‘á»‹nh cá»§a HieuUngAI lÃ  báº­t
        private bool CoThemNhanhBienSo { get { return Edition.HasPlate && currentCamera != null && !string.IsNullOrEmpty(currentCamera.GPS) && hieuUngAIs.isNDBienSo; } }
        private bool CoThemNhanhKhuonMat { get { return currentCamera != null && !string.IsNullOrEmpty(currentCamera.GPS) && hieuUngAIs.isNDKhuonMat; } }

        /// <summary>Hai nÃºt á»Ÿ chÃ¢n Ã´ camera chá»‰ hiá»‡n khi Ä‘Ã£ Ä‘Äƒng nháº­p; nÃºt thÃªm nhanh cÃ²n cáº§n camera báº­t chá»©c nÄƒng thÃªm Ä‘Æ°á»£c.</summary>
        public void UpdateTileButtons(bool loggedIn)
        {
            btnImageSetting.Visible = loggedIn;
            btnQuickAdd.Visible = pnlButtonGap.Visible = loggedIn && (CoThemNhanhBienSo || CoThemNhanhKhuonMat);
            tipInfo.SetToolTip(btnQuickAdd, StaticPool.language != "en-US" ? "ThÃªm nhanh tá»« camera" : "Quick add from camera");
        }

        // cÃ¹ng thÃ´ng sá»‘ vá»›i NhanDangBienSo (lÃºc camera tá»± nháº­n dáº¡ng) Ä‘á»ƒ káº¿t quáº£ giá»‘ng nhau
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
                        ? (en ? "You are not logged in yet" : "Báº¡n chÆ°a Ä‘Äƒng nháº­p")
                        : (en ? "Your account is not authorized to do this" : "TÃ i khoáº£n cá»§a báº¡n khÃ´ng Ä‘Æ°á»£c quyá»n thao tÃ¡c nÃ y"),
                        StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // cáº¥u hÃ¬nh cÃ³ thá»ƒ Ä‘Æ°á»£c náº¡p láº¡i (camera dá»±ng láº¡i) khi cá»­a sá»• Ä‘ang má»Ÿ: lÃºc Ä‘Ã³ chá»¥p tráº£ false
                Func<string, bool> chup = duongDan => !IsDisposed && !prepareToStop && currentCamera.videoSourcePlayer != null
                    && LuuKhungHinh(currentCamera, duongDan);
                using (var frm = new QuickAddForm("CAM" + (indexCamera + 1), chup, CoThemNhanhBienSo, CoThemNhanhKhuonMat, ThongSoNhanDangBienSo()))
                    frm.ShowDialog(FindForm());
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lá»—i thÃªm nhanh tá»« camera", ex, new { cameraId = currentCamera.ID });
            }
        }
        #endregion

        private void ucCamera_Load(object sender, EventArgs e)
        {
        }
    }
}
