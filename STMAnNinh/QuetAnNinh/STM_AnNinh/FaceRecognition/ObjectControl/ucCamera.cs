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
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using AForge.Vision.Motion;
using CefSharp;
using CefSharp.DevTools.IO;
using CefSharp.DevTools.Network;
using CefSharp.DevTools.SystemInfo;
using ClipperLib;
using FluentFTP;
using FluentFTP.Exceptions;
using FluentFTP.Helpers;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Devices;
using Nest;
using Newtonsoft.Json;
using RestSharp;
using SilverSea.Files;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SPM;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static Google.Protobuf.WellKnownTypes.Field.Types;
using Rectangle = System.Drawing.Rectangle;

namespace STM_AnNinh
{
    public delegate void NhanDangBSCompleteEventHandler(object sender, List<KetQuaObjectAI> listKQBienSos);
    public delegate void NhanDangKMCompleteEventHandler(object sender, List<KetQuaObjectAI> listKQKhuonMats);
    public delegate void NhanDangDamDongCompleteEventHandler(object sender, KetQuaObjectAI kqDamDong);
    public delegate void NhanDangVungCamCompleteEventHandler(object sender, KetQuaObjectAI kqVungCam);
    public delegate void NhanDangDanhNhauCompleteEventHandler(object sender, KetQuaObjectAI kqDanhNhau);
    //public delegate void NhanDangDanhNhauCompleteEventHandler(object sender, KetQuaObjectAI kqDanhNhau);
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
        private System.Timers.Timer saveFtpTimer = new System.Timers.Timer();
        private System.Windows.Forms.Timer autoCaptureTimer = new System.Windows.Forms.Timer();

        private string selected_ai = "";
        private HieuUngAI hieuUngAIs = new HieuUngAI();

        private string tenCameras = "Chưa thiết lập";

        public ConcurrentDictionary<FileChoXoa,DateTime> listFileChoXoas = new ConcurrentDictionary<FileChoXoa, DateTime>();

        public ConcurrentDictionary<string, string> listFileCoDuLieu_KMs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_BSs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_DamDongs = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_VungCams = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_DanhNhaus = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_Ngas = new ConcurrentDictionary<string, string>();
        public ConcurrentDictionary<string, string> listFileCoDuLieu_RoiDis = new ConcurrentDictionary<string, string>();
        private SilverSea_MqttClient mqtt_subcriber = new SilverSea_MqttClient("RetainedMessages_Publisher.json");
        ConcurrentQueue<FileUploadItem> listFileToUpload = new ConcurrentQueue<FileUploadItem>();
        private double KinhDo = 0;
        private double ViDo = 0;
        public int indexCamera = -1;
        private int ChanelIDCamView100 { get; set; } = 0;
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

        private bool allowSyncImageToServer = false;
        public ucCamera()
        {
            InitializeComponent();

            // saveESTimer timer
            saveESTimer.AutoReset = true;
            saveESTimer.Interval = 50; //mili second
            saveESTimer.Elapsed += new System.Timers.ElapsedEventHandler(SaveESTimer_Tick);
            GC.KeepAlive(saveESTimer);

            // saveFtpTimer timer
            saveFtpTimer.AutoReset = true;
            saveFtpTimer.Interval = 150; //mili second
            saveFtpTimer.Elapsed += new System.Timers.ElapsedEventHandler(SaveFtpTimer_Tick);
            GC.KeepAlive(saveFtpTimer);

            if (MainForm.configs.oemInfo.Contains("BTLTD"))
            {
                lnkDangKyXe.SafeInvoke(d => d.Visible = true);
            }
        }
        FileSystemWatcher watcher1 = null;
        #region start/stop camera
        public void Start()
        {
            try
            {
                allowSyncImageToServer = Configuration.allowSaveToFTP;

                if (currentCamera != null)
                {
                    prepareToStop = false;

                    // lấy các setting AI của camera
                    hieuUngAIs = JsonConvert.DeserializeObject<HieuUngAI>(currentCamera.GPS);

                    if (hieuUngAIs == null)
                    {
                        hieuUngAIs = new HieuUngAI();
                    }

                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.Text = currentCamera.Name + " [" + selected_ai + "]";
                    

                    ChanelIDCamView100 = currentCamera.Chanel;

                    // start camera
                    currentCamera.CameraError += new CameraErrorEventHandler(camera_CameraError);
                    //currentCamera.DisplayRate = 2;
                    currentCamera.ShowOverlayFrameRate = true;

                    //if (currentCamera.LaneLocation != "")
                    

                    currentCamera.Start();
                    //if (currentCamera.TextOverlay != "")
                    //    tenCameras = currentCamera.TextOverlay;
                    if (currentCamera.videoSourcePlayer != null)
                    {
                        ((Control)currentCamera.videoSourcePlayer).Name = "videoSourcePlayer";
                        ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                        ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);

                        if (!MainForm.configs.khongHienThiVideo)
                        {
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
                            }
                        }

                    }

                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    labelCameraName.Text = currentCamera.Name + " [" + selected_ai + "]";

                    if (currentCamera.CaptureMode == 0)
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkGreen);
                    else if (currentCamera.CaptureMode == 1)
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkBlue);
                    else if (currentCamera.CaptureMode == 2 || currentCamera.CaptureMode == 3)
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkOrange);
                    else
                        labelCameraName.SafeInvoke(d => d.ForeColor = Color.Red);

                    labelDetectionTime1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);
                    lblMotionLevel1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);


                    saveESTimer.Start();
                    saveFtpTimer.Start();

                    try
                    {
                        if (currentCamera.CaptureMode == 3)
                        {
                            #region fileWatcher                      
                            string fileWatcher1 = @"C:\DuLieuAnh\ChupAnhAIResize\Cam" + currentCamera.ID;

                            //xoa het file trong folder khi bat phan mem
                            try
                            {
                                //Tạo thư mục nếu chưa tồn tại
                                if (!Directory.Exists(fileWatcher1))
                                {
                                    Directory.CreateDirectory(fileWatcher1);
                                }
                                DirectoryInfo di1 = new DirectoryInfo(fileWatcher1);
                                FileInfo[] files1 = di1.GetFiles();
                                foreach (FileInfo file in files1)
                                {
                                    file.Delete();
                                }
                            }
                            catch (Exception ex)
                            {
                            }

                            if (watcher1 != null)
                            {
                                watcher1.EnableRaisingEvents = false;
                                watcher1.Dispose();
                                watcher1 = null;
                            }

                            // Tạo mới
                            watcher1 = new FileSystemWatcher(fileWatcher1)
                            {
                                NotifyFilter = NotifyFilters.Attributes
                                             | NotifyFilters.CreationTime
                                             | NotifyFilters.DirectoryName
                                             | NotifyFilters.FileName
                                             | NotifyFilters.LastAccess
                                             | NotifyFilters.LastWrite
                                             | NotifyFilters.Security
                                             | NotifyFilters.Size,
                                Filter = "*.json",
                                IncludeSubdirectories = false,
                                EnableRaisingEvents = true
                            };

                            watcher1.Created += OnCreated1;

                            #endregion
                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " start error: " + ex.ToString());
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
                if (hieuUngAIs.isDamDong)
                    selected_ai += "DD(" + numOfHeadTask + "),";
                if (hieuUngAIs.isVungCam)
                    selected_ai += "VC(" + numOfHeadTask + "),";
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
                    //if (hieuUngAIs.isDamDong)
                    //{
                    //    //StaticPool.isCoDamDong = true;

                    //    if (hieuUngAIs.isVungCam)
                    //    {
                    //        //StaticPool.isCoVungCam = true;
                    //        selected_ai += "ĐĐ,VC(" + numOfHeadTask + "),";
                    //    }
                    //    else
                    //    {
                    //        selected_ai += "ĐĐ(" + numOfHeadTask + "),";
                    //    }

                    //}
                    //if (hieuUngAIs.isVungCam)
                    //{
                    //    //StaticPool.isCoVungCam = true;
                    //    selected_ai += "VC(" + numOfHeadTask + "),";
                    //}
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
            if(currentCamera != null)
            {
                currentCamera.SignalToStop();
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
                    currentCamera.SignalToStop();
                    currentCamera.Stop();
                    currentCamera.CameraError -= new CameraErrorEventHandler(camera_CameraError);
                }

                saveESTimer.Stop();
                saveFtpTimer.Stop();
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " stop error: " + ex.ToString());
            }
        }

        public async void StopToExit()
        {
            try
            {
                if (listFileToUpload != null && listFileToUpload.Count > 0)
                {
                    List<FileUploadItem> allItems = new List<FileUploadItem>();
                    while (listFileToUpload.TryDequeue(out var item))
                    {
                        allItems.Add(item);
                    }
                    if (allItems.Count > 0)
                    {
                        var tasks = new List<Task>();

                        foreach (var obj in allItems)
                        {
                            foreach (var filePath in obj.Files)
                            {
                                tasks.Add(Task.Run(() =>
                                {
                                    if (!fileUploader.UploadFilePro(filePath, filePath))
                                    {
                                        AddErrorFileToES(filePath);
                                    }
                                }));
                            }
                        }

                        await Task.WhenAll(tasks);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error while stop to exit: " + ex);
                StaticPool.SaveToLogFile("error while stop to exit: " + ex);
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
                frmViewCamera frm = new frmViewCamera();
                frm.CurrentCamera = currentCamera;
                frm.ShowDialog(this);
            }
        }
        #endregion

        #region TimerCapture
        public async void StartAnalyze()
        {
            try
            {
                if (hieuUngAIs != null)
                {
                    // hiển thị vùng cấm
                    if (hieuUngAIs.isVungCam && StaticPool.isCoVungCam)
                    {
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyVungCam;
                        currentCamera.DisplayMotionPolygon = true;
                    }
                    else if (hieuUngAIs.isRoiDi && StaticPool.isCoNguoiRoiViTri)
                    {
                        ///MainForm.configs.isCoDD = true;
                        currentCamera.MotionPolygonPoints = hieuUngAIs.polyRoiDi;
                        currentCamera.DisplayMotionPolygon = true;
                    }
                    else
                    {
                        currentCamera.MotionPolygonPoints = null;
                    }
                    double.TryParse(hieuUngAIs.kinhDo + "", out KinhDo);
                    double.TryParse(hieuUngAIs.viDo + "", out ViDo);
                }

                currentCamera.DisplayLPRRegion = hieuUngAIs.isHienThiVungND;
                currentCamera.LPRRegionColor = Color.Lime;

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

                    if (hieuUngAIs.isVungCam)
                    {
                        if (hieuUngAIs.polyVungCam != null && hieuUngAIs.polyVungCam.Count > 0)
                        {
                            currentCamera.DisplayMotionPolygon = true;
                            currentCamera.MotionPolygonColor = Color.Yellow;
                        }
                    }
                    MainForm.configs.LogInfo("Start Lane Analyze - " + currentCamera.Name);
                }
                else if (currentCamera.CaptureMode == 2 || currentCamera.CaptureMode == 3)
                {
                    MainForm.configs.DeleteImageFolderC("Cam" + currentCamera.ID);

                    autoCaptureTimer.Tick -= new EventHandler(autoCaptureTimer_Tick);
                    autoCaptureTimer.Stop();
                    if (currentCamera.CaptureMode == 3)
                        autoCaptureTimer.Interval = 200;//5fps       
                    else
                        autoCaptureTimer.Interval = MainForm.configs.timerNDKM;

                    autoCaptureTimer.Tick += new EventHandler(autoCaptureTimer_Tick);
                    autoCaptureTimer.Start();
                    GC.KeepAlive(autoCaptureTimer);
                }
                else if (currentCamera.CaptureMode == 4)
                {
                    StartMqttClient();
                }

                indexToanCanh = -1;
                if (hieuUngAIs != null && hieuUngAIs.idCamToanCanh >= 0)
                {
                    for (int i = 0; i < MainForm.configs.tblCameras.Count; i++)
                    {
                        if (hieuUngAIs.idCamToanCanh == MainForm.configs.tblCameras[i].ID)
                        {
                            indexToanCanh = i;
                            break;
                        }
                    }
                    
                }

                tenCameras = currentCamera.Name;

                try
                {
                    if (TryParseRectangle(currentCamera.LPRRegions, out Rectangle rect))
                    {
                        vungND = rect;
                    }
                    else vungND = new Rectangle(0, 0, 0, 0);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    StaticPool.SaveToLogFile(ex.ToString());
                }

            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
            

            //ftpService = new FTPService("ftp://192.168.0.145", "user", "Admin@12345");
            //await ftpService.StartAsync();
        }
        private bool TryParseRectangle(string input, out Rectangle rect)
        {
            rect = Rectangle.Empty;

            if (string.IsNullOrWhiteSpace(input)) return false;

            var parts = input.Split(',');
            if (parts.Length != 4) return false;

            if (int.TryParse(parts[0], out int x) &&
                int.TryParse(parts[1], out int y) &&
                int.TryParse(parts[2], out int width) &&
                int.TryParse(parts[3], out int height))
            {
                rect = new Rectangle(x, y, width, height);
                return true;
            }

            return false;
        }
        public async void StopAnalyze()
        {
            //await ftpService.StopAsync();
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
            StopMqttClient();
            isSettingMotionZone1 = false;
            MainForm.configs.LogInfo("Stop Lane Analyze - " + currentCamera.Name);
        }
        private void StartMqttClient()
        {
            try
            {
                MainForm.configs.DeleteSnapshotTempFiles();

                if (MainForm.configs.thongTinMQTTServer.isSuDungMQTT && currentCamera.CaptureMode == 4 && !string.IsNullOrEmpty(hieuUngAIs.topicMQTT))
                {
                    // mqtt pulisher
                    mqtt_subcriber.ServerIP = MainForm.configs.thongTinMQTTServer.serverIP;
                    mqtt_subcriber.serverPort = MainForm.configs.thongTinMQTTServer.serverPort;
                    mqtt_subcriber.QoSMode = 1;
                    mqtt_subcriber.ServerUserName = MainForm.configs.thongTinMQTTServer.mqttUserName + "";
                    string pass = "";
                    if (!string.IsNullOrEmpty(MainForm.configs.thongTinMQTTServer.mqttPassword))
                    {
                        pass = CryptorEngine.Decrypt(MainForm.configs.thongTinMQTTServer.mqttPassword, true);
                    }
                    mqtt_subcriber.ServerPassword = pass;
                    mqtt_subcriber.Start();

                    var lsts = new List<string>();
                    lsts.Add(hieuUngAIs.topicMQTT);
                    
                    mqtt_subcriber.MqttLogOutput += Mqtt_subcriber_MqttLogOutput;
                    mqtt_subcriber.Subscribe(lsts);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void Mqtt_subcriber_MqttLogOutput(object sender, string message)
        {
            try
            {
                if (!prepareToStop)
                {
                    Console.WriteLine(message);
                    MQTT_WebBaoCao_BS mqtt_WebBaoCao_AN = JsonConvert.DeserializeObject<MQTT_WebBaoCao_BS>(message);
                    {
                        DateTime eventDatetime = DateTime.ParseExact(mqtt_WebBaoCao_AN.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        string tenBang = "tblEventDanhNhau_" + eventDatetime.ToString("yyyy_MM");
                        long IDEvent = mqtt_WebBaoCao_AN.IDEvent;

                        KetQuaObjectAI ketQuaObjectAI = new KetQuaObjectAI()
                        {
                            IpMayXuLy = "127.0.0.1",
                            TenCam = mqtt_WebBaoCao_AN.viTri,
                            EventDateTime = eventDatetime,
                            IdEvent = IDEvent,
                            PathImageAIObj = mqtt_WebBaoCao_AN.fileAnhAN,
                            PathImageToanCanh = mqtt_WebBaoCao_AN.fileAnh,
                            PathImageToanCanhVeHinh = mqtt_WebBaoCao_AN.fileAnh,
                            LoaiBaoCao = "danh_nhau",
                            KinhDo = KinhDo.ToString(),
                            ViDo = ViDo.ToString(),
                            TenBang = tenBang
                        };
                        if (NhanDangDanhNhauCompleteEvent != null)
                        {
                            NhanDangDanhNhauCompleteEvent(this, ketQuaObjectAI);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }

        private void StopMqttClient()
        {
            try
            {
                if (MainForm.configs.thongTinMQTTServer.isSuDungMQTT && currentCamera.CaptureMode == 4 && !string.IsNullOrEmpty(hieuUngAIs.topicMQTT))
                {
                    mqtt_subcriber.MqttLogOutput -= Mqtt_subcriber_MqttLogOutput;
                    // mqtt pulisher
                    mqtt_subcriber.Stop();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private DateTime lastTimeUpdateAITask = DateTime.UtcNow;
        private async void autoCaptureTimer_Tick(object sender, EventArgs e)
        {
            if (currentCamera != null && !prepareToStop && !StaticPool.prepareToRestartOrShutdown)
            {
                //Task.Run(() => ChupAnhAsync());
                await ChupAnhAsync();

                // cập nhật số task đang xử lý
                if (DateTime.UtcNow.Subtract(lastTimeUpdateAITask).TotalMilliseconds > 1000)
                {
                    lastTimeUpdateAITask = DateTime.UtcNow;
                    selected_ai = get_selected_ai_description(hieuUngAIs);
                    //labelCameraName.SafeInvoke(d => d.Text = currentCamera.Name + " [" + selected_ai + "]");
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
        private DateTime lastTimeCoChay = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeCanhBaoKhauTrangKinhRam = DateTime.UtcNow.AddDays(-1);
        private DateTime lastTimeXuLyNga = DateTime.UtcNow;
        private DateTime lastTimeXuLyRoiDi = DateTime.UtcNow;
        private Rectangle vungND = new Rectangle(0, 0, 0, 0);
        volatile long[] countTaskChupAnh = new long[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        /// <summary>
        /// Index camera toàn cảnh trên danh sách
        /// </summary>
        public int indexToanCanh = -1;
        private async Task ChupAnhAsync()
        {
 
            try
            {
                bool isTiepTuc = true;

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
                            if (currentCamera.CaptureMode == 3)//chỉ chụp ảnh theo chu kỳ thời gian
                            {
                                Interlocked.Increment(ref countTaskChupAnh[0]);
                                string imageFolder1 = MainForm.configs.CreateImageFolderC("Cam" + currentCamera.ID);
                                //Console.WriteLine(imageFolder1);
                                string anhGoc1 = imageFolder1 + "\\" + countTaskChupAnh[0].ToString("D10") + ".jpg";
                                string fileJson = imageFolder1 + "\\" + countTaskChupAnh[0].ToString("D10") + ".json";
                                //tạo file .json
                                string fileAnh = anhGoc1;
                                string tencam = tenCameras;
                                string diaDiem = currentCamera.LaneLocation;
                                double scorelimit = MainForm.configs.diemDoiChieuGH;
                                int nguongChonTrackbarDoiChieu = MainForm.configs.nguongChonTrackbarDoiChieu;
                                //Nếu có giới hạn theo camera thì tính điểm theo giới hạn thì tính toán lại socrelimit
                                if (hieuUngAIs.nguongChonTrackbarDoiChieu > 0)
                                {
                                    nguongChonTrackbarDoiChieu = hieuUngAIs.nguongChonTrackbarDoiChieu;
                                    scorelimit = (nguongChonTrackbarDoiChieu * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
                                }

                                //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " scorelimit = " + scorelimit.ToString());

                                ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
                                ttRequet.input_img_path = fileAnh;

                                string imageFolder = MainForm.configs.CreateImageFolder("Cam" + currentCamera.ID);
                                string anhGoc = imageFolder + "\\" + ngayGio.ToString("HHmmss_fff") + "_Cam" + currentCamera.ID.ToString() + "_View100ID_" + currentCamera.Chanel.ToString() + "_" + ChanelIDCamView100.ToString() + "_" + hieuUngAIs.maSoHuongGS.ToString() + "BBAI.jpg";


                                ttRequet.output_img_path = anhGoc;
                                ttRequet.cam_name = tencam;
                                ttRequet.cam_location = diaDiem;
                                ttRequet.cam_group_name = "";
                                ttRequet.max_result = 1;
                                ttRequet.min_score = scorelimit;
                                ttRequet.rec_gh_x = vungND.X;
                                ttRequet.rec_gh_y = vungND.Y;
                                ttRequet.rec_gh_w = vungND.Width;
                                ttRequet.rec_gh_h = vungND.Height;
                                ttRequet.face_w_min = currentCamera.MinFaceWidth;
                                ttRequet.face_w_max = currentCamera.MaxFaceWidth;
                                ttRequet.face_h_min = currentCamera.MinFaceHeight;
                                ttRequet.face_h_max = currentCamera.MaxFaceHeight;
                                ttRequet.faceAI_mode = 1;
                                ttRequet.save_database = 1; // Luu du lieu nhan dang vao luon Elastis Search
                                string datastring = JsonConvert.SerializeObject(ttRequet, Formatting.Indented);
                                File.WriteAllText(fileJson, datastring);

                                currentCamera.SaveCurrentVideoFrame(anhGoc1);

                                if (listFileChoXoas.Count > 1000)
                                {
                                    listFileChoXoas.Clear();
                                }

                                FileChoXoa fileChoXoa = new FileChoXoa();
                                fileChoXoa.fileanh = anhGoc1;
                                listFileChoXoas.TryAdd(fileChoXoa, DateTime.Now);
                                FileChoXoa fileChoXoa2 = new FileChoXoa();
                                fileChoXoa2.fileanh = fileJson;
                                listFileChoXoas.TryAdd(fileChoXoa2, DateTime.Now);
                            }
                            else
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
                                    if (DateTime.UtcNow.Subtract(lastTimeXuLyVungCam).TotalMilliseconds >= hieuUngAIs.timerVungCam)
                                    {
                                        lastTimeXuLyVungCam = DateTime.UtcNow;
                                        isCoChupAnhVungCam = true;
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
                                        lastTimeXuLyChay = DateTime.UtcNow;
                                        isCoChupAnhKC = true;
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
                                        checkLuuAnhGoc = currentCamera.SaveCurrentVideoFrame(anhGoc);

                                    if (checkLuuAnhGoc)
                                    {
                                        FileChoXoa fileChoXoa = new FileChoXoa();
                                        fileChoXoa.fileanh = anhGoc;
                                        string anhTC = "";
                                        //Kiểm tra có camera toàn cảnh thì chụp thêm camera toàn cảnh
                                        if (indexToanCanh >= 0 && indexToanCanh <= MainForm.configs.Cameras.Count - 1)
                                        {
                                            anhTC = anhGoc + "TC.jpg";
                                            bool checkLuuAnhTC = MainForm.configs.Cameras[indexToanCanh].SaveCurrentVideoFrame(anhTC);
                                            if (checkLuuAnhTC)
                                            {
                                                fileChoXoa.fileanhTC = anhTC;
                                            }
                                            else fileChoXoa.fileanhTC = "";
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

                                            if (currentCamera.GetLPRRectangles() != null)
                                            {
                                                if (currentCamera.GetLPRRectangles().Length > 0)
                                                {
                                                    recGioiHan = currentCamera.GetLPRRectangles()[0];
                                                }
                                            }

                                            Task.Run(() => NhanDangBienSo(anhChupYeuCauNDBS, recGioiHan, MainForm.configs.useMultiPart));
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

                                            Task.Run(() => NhanDangAINguoi(isCoChupAnhVungCam, isCoChupAnhDD, isCoChupAnhRoiDi, anhGoc, ngayGio, recGioiHan));
                                        }
                                        #endregion

                                        #region khói cháy
                                        if (isCoChupAnhKC)
                                        {
                                            fileChoXoa.isCoNDChay = true;
                                            Rectangle recGioiHan = new Rectangle(0, 0, 0, 0);

                                            Task.Run(() => NhanDangAIKhoiChay(anhGoc, ngayGio, recGioiHan));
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
                    }

                    st.Stop();
                    if (MainForm.configs.thoigianStartPhanMem.AddMinutes(2) < DateTime.Now && MainForm.configs.gioiHanTongThoiGianNhanDang > 2000 && st.ElapsedMilliseconds > MainForm.configs.gioiHanTongThoiGianNhanDang)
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
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", ChupAnh error: " + ex.ToString());
            }
        }
        #endregion

        #region Task nhan dang bien so

        ConcurrentQueue<ObjectBS_ElasticSearch> hangDoiLuuES = new ConcurrentQueue<ObjectBS_ElasticSearch>();
        ConcurrentDictionary<string, DateTime> DanhSachBienSoOkGanNhat = new ConcurrentDictionary<string, DateTime>();
        private int numOfANPRTask = 0;
        //bool isHienBienSoDebug = false;

        private async Task NhanDangBienSo(AnhChupNhanDang anhChupYeuCauNDBS, Rectangle recGioiHan, bool useMultiPart = true)
        {
            try
            {
                Action myaction = () =>
                {

                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " start NDBS, " + anhChupYeuCauNDBS.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                    Interlocked.Increment(ref numOfANPRTask);

                    #region send request to ANPR server
                    string diaChiAPI = "http://" + MainForm.configs.apiBienSoIP + ":" + MainForm.configs.apiBienSoPort.ToString();

                    if (hieuUngAIs.isChayAiBS2)
                        diaChiAPI = "http://" + MainForm.configs.apiBienSoIP + ":" + (MainForm.configs.apiBienSoPort + 1).ToString();

                    var client = new RestSharp.RestClient(diaChiAPI);
                    client.Timeout = 60000;

                    var request = new RestSharp.RestRequest
                    {
                        Resource = (useMultiPart ? "/ndbs" : "/NhanDangBienSoAI") + apiIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    //request.RequestFormat = DataFormat.Json;

                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();

                    if (useMultiPart)
                    {
                        request.AddFile("file", anhChupYeuCauNDBS.pathAnhChup);
                    }
                    else
                        ttRequet.fileanh = anhChupYeuCauNDBS.pathAnhChup;
                    ttRequet.rec_gh_x = recGioiHan.X;
                    ttRequet.rec_gh_y = recGioiHan.Y;
                    ttRequet.rec_gh_w = recGioiHan.Width;
                    ttRequet.rec_gh_h = recGioiHan.Height;
                    ttRequet.plate_w_min = currentCamera.MinPlateWidth;
                    ttRequet.plate_w_max = currentCamera.MaxPlateWidth;
                    ttRequet.plate_h_min = currentCamera.MinPlateHeight;
                    ttRequet.plate_h_max = currentCamera.MaxPlateHeight;
                    //ttRequet.modexuly = 3;      // 0 - full, 1-Detection only, 2-OCR only, 3 - full va thêm nhận dạng màu xe, 4 chỉ nhận dạng màu xe
                    //ttRequet.crop_plate = 1;    // 0 - khong tra ve cropt bien so , 1 - tra ve cropt bien so
                    //ttRequet.crop_vehicle = 1;  // 0 - khong tra ve cropt phuong tien, 1 - tra ve cropt phuong tien
                    ttRequet.modexuly = 0;//AI_BienSo_Chien 0 - bienso + phanloai, 1 - Bien so only, 2 - OCR only, 3 - bienso + phanloai + mauxe, 4 - mauxe only (mau xe co dau xe, duoi xe)
                    ttRequet.key = MainForm.configs.apiBienSoKey;

                    if (useMultiPart)
                        request.AddParameter("request_json", JsonConvert.SerializeObject(ttRequet));
                    else
                        request.AddJsonBody(ttRequet);

                    // Gửi Request tới server nhận dạng Biển số
                    var response = client.Execute(request);
                    #endregion

                    stopwatch.Stop();

                    #region Xử lý Response & đẩy kết quả vào hàng đợi để xử lý lưu vào CSDL thông qua BackGroundWoker
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (response.Content != "" && response.Content.Length > 3)
                        {
                            //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", response.Content = " + response.Content);

                            #region Loại bỏ danh sách biển số gần nhất cách hiện tại 60 giây
                            if (DanhSachBienSoOkGanNhat.Count > 0)
                            {
                                List<string> listKeyBSLoaiBos = new List<string>();



                                // Các biển số cách thời điểm hiện tại trên 60s sẽ được đưa vào loại bỏ

                                //listKeyBSLoaiBos =  DanhSachBienSoOkGanNhat.Where(ds =>ds.Value.AddSeconds(60)<=DateTime.Now).Select(ds => ds.Key).ToList();

                                foreach (KeyValuePair<string, DateTime> bsOKGanNhat in DanhSachBienSoOkGanNhat)
                                {
                                    if (bsOKGanNhat.Value.AddSeconds(60) <= DateTime.Now)
                                    {
                                        listKeyBSLoaiBos.Add(bsOKGanNhat.Key);
                                    }
                                }
                                // Duyệt trong danh sách các biển số gần đây, biển số nào thuộc danh sách loại bỏ sẽ được remove khỏi "DanhSachBienSoOkGanNhat"
                                if (listKeyBSLoaiBos.Count > 0)
                                {
                                    for (int k = 0; k < listKeyBSLoaiBos.Count; k++)
                                    {
                                        DanhSachBienSoOkGanNhat.TryRemove(listKeyBSLoaiBos[k], out DateTime outDateTimeRemove);
                                    }
                                }
                            }
                            #endregion

                            // List đối tượng trong kết quả trả về từ server AI Biển Số
                            TraLoiFull_AI_BS traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_BS>(response.Content);
                            List<BienSoAI> listBSTraloi = traLoiFull_AI.listBienSos;

                            if (listBSTraloi != null && listBSTraloi.Count > 0)
                            {
                                List<RecAI> XeMayRecs = new List<RecAI>();
                                List<RecAI> XeConRecs = new List<RecAI>();
                                List<RecAI> XeTaiRecs = new List<RecAI>();
                                List<RecAI> XeKhachRecs = new List<RecAI>();
                                List<RecAI> XeContainerRecs = new List<RecAI>();

                                for (int i = 0; i < traLoiFull_AI.listLoaiXes.Count; i++)
                                {
                                    LoaiXeAI loaiXeAI = traLoiFull_AI.listLoaiXes[i];
                                    RecAI recAI = new RecAI();
                                    recAI.rec_x = loaiXeAI.rec_x;
                                    recAI.rec_y = loaiXeAI.rec_y;
                                    recAI.rec_w = loaiXeAI.rec_w;
                                    recAI.rec_h = loaiXeAI.rec_h;

                                    if (loaiXeAI.loaixe == "motor")
                                    {
                                        XeMayRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "car")
                                    {
                                        XeConRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "truck")
                                    {
                                        XeTaiRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "bus")
                                    {
                                        XeKhachRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "container")
                                    {
                                        XeContainerRecs.Add(recAI);
                                    }
                                }
                                for (int i = 0; i < traLoiFull_AI.listLoaiXeNgoaiVungs.Count; i++)
                                {
                                    LoaiXeAI loaiXeAI = traLoiFull_AI.listLoaiXeNgoaiVungs[i];
                                    RecAI recAI = new RecAI();
                                    recAI.rec_x = loaiXeAI.rec_x;
                                    recAI.rec_y = loaiXeAI.rec_y;
                                    recAI.rec_w = loaiXeAI.rec_w;
                                    recAI.rec_h = loaiXeAI.rec_h;

                                    if (loaiXeAI.loaixe == "motor")
                                    {
                                        XeMayRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "car")
                                    {
                                        XeConRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "truck")
                                    {
                                        XeTaiRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "bus")
                                    {
                                        XeKhachRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "container")
                                    {
                                        XeContainerRecs.Add(recAI);
                                    }
                                }

                                listFileCoDuLieu_BSs.TryAdd(anhChupYeuCauNDBS.pathAnhChup, anhChupYeuCauNDBS.pathAnhChup);

                                string pathAnhGoc = anhChupYeuCauNDBS.pathAnhChup;
                                string pathAnhTC2 = anhChupYeuCauNDBS.pathAnhChupTC;
                                string pathAnhVeHinh = pathAnhGoc + string.Format(".VeHinhBS.jpg");
                                Bitmap bmpAnhGoc = new Bitmap(Image.FromFile(pathAnhGoc));
                                int max_width = bmpAnhGoc.Width;
                                int max_height = bmpAnhGoc.Height;

                                if (!File.Exists(pathAnhVeHinh))
                                {
                                    LuuAnhTCVeHinhBS(bmpAnhGoc, pathAnhVeHinh, listBSTraloi);
                                }

                                #region Duyệt từng biển số trong kết quả server AI Biển số trả về
                                for (int i = 0; i < listBSTraloi.Count; i++)
                                {
                                    #region thông tin đọc được từ [listBienSos] trong response AI
                                    string bienSo = listBSTraloi[i].bienso;   //= "";
                                    int loaiXe = listBSTraloi[i].loaixe;      //(-1)- xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto
                                    int maubien_int = listBSTraloi[i].maubien;//0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
                                    double gocnghieng = listBSTraloi[i].gocnghieng;// = 0;

                                    int rec_x = listBSTraloi[i].rec_x;
                                    int rec_y = listBSTraloi[i].rec_y;
                                    int rec_w = listBSTraloi[i].rec_w;
                                    int rec_h = listBSTraloi[i].rec_h;
                                    Rectangle rectBienSo = new Rectangle(rec_x, rec_y, rec_w, rec_h);

                                    float confidence = listBSTraloi[i].confident; // confident biển số 
                                    int idNhanVien = listBSTraloi[i].idNhanVien; // = -1;
                                    string tenNhanVien = listBSTraloi[i].tenNhanvien; // = "";

                                    //float confidence_bs_format = listBSTraloi[i].confident_bs_format;// confident biển số đúng format
                                    //string plate_image = listBSTraloi[i].plate_image;// = "";

                                    //string vehicleType_loaixe = listBSTraloi[i].vehicle_type.loaixe; //car,truck, motor, bus

                                    //int vehicleType_rec_x = listBSTraloi[i].vehicle_type.rec_x;
                                    //int vehicleType_rec_y = listBSTraloi[i].vehicle_type.rec_y;
                                    //int vehicleType_rec_w = listBSTraloi[i].vehicle_type.rec_w;
                                    //int vehicleType_rec_h = listBSTraloi[i].vehicle_type.rec_h;
                                    //Rectangle rectPhuongTien = new Rectangle(vehicleType_rec_x, vehicleType_rec_y, vehicleType_rec_w, vehicleType_rec_h);

                                    //float vehicleType_confidence = listBSTraloi[i].vehicle_type.confident;//= 0;
                                    //string vehicleType_mauxe = listBSTraloi[i].vehicle_type.mauxe;//= "";
                                    //float vehicleType_confidence_mx = listBSTraloi[i].vehicle_type.confident_mx;//= 0;
                                    //string vehicleType_dauduoi = listBSTraloi[i].vehicle_type.dauduoi;//= "";
                                    //float vehicleType_confidence_dauduoi = listBSTraloi[i].vehicle_type.confident_dauduoi;//= 0;
                                    //string vehicleType_vehicle_image = listBSTraloi[i].vehicle_type.vehicle_image;//= "";

                                    #endregion

                                    long tgNhanDang = stopwatch.ElapsedMilliseconds;

                                    if (bienSo != "" && bienSo.Length >= 3)
                                    {
                                        string pathAnhCropBienSo = pathAnhGoc + string.Format("{0}.jpgBS.jpg", (i + 1).ToString());
                                        string pathAnhCropPhuongTien = pathAnhGoc + string.Format("{0}.jpgPT.jpg", (i + 1).ToString());

                                        #region Sử dụng C# để lưu ảnh cropt Biển số & Phương tiện

                                        LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropBienSo, rectBienSo);
                                        //tìm loại xe trùng khớp
                                        Rectangle recLoaiXeTrungKhop = Rectangle.Empty;
                                        string VehicleTypeByAI = "";
                                        TimLoaiXeTrungKhop(rectBienSo, XeMayRecs, XeConRecs, XeTaiRecs, XeKhachRecs, XeContainerRecs, ref recLoaiXeTrungKhop, ref VehicleTypeByAI);
                                        if (recLoaiXeTrungKhop == Rectangle.Empty)
                                        {
                                            int rec_x_ = rectBienSo.X;
                                            int rec_y_ = rectBienSo.Y;
                                            int rec_w_ = rectBienSo.Width;
                                            int rec_h_ = rectBienSo.Height;
                                            rec_x_ = Convert.ToInt32(rec_x_ - rec_w_ * 0.5);
                                            rec_y_ = Convert.ToInt32(rec_y_ - 1.3 * rec_h_);
                                            rec_w_ = 2 * rec_w_;
                                            rec_h_ = Convert.ToInt32(2 * 1.3 * rec_h_);
                                            if (rec_x_ < 0)
                                                rec_x_ = 0;
                                            if (rec_y_ < 0)
                                                rec_y_ = 0;
                                            recLoaiXeTrungKhop = new Rectangle(rec_x_, rec_y_, rec_w_, rec_h_);
                                        }

                                        LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropPhuongTien, recLoaiXeTrungKhop);

                                        //Rectangle rectPhuongTienEdit = rectPhuongTien;
                                        //string tempLoaiXe = listBSTraloi[i].vehicle_type.loaixe; //car,truck, motor, bus

                                        //if (rectPhuongTien.Width > rectPhuongTien.Height)
                                        //{
                                        //    rectPhuongTienEdit.X = rectPhuongTien.X;
                                        //    rectPhuongTienEdit.Width = rectPhuongTien.Width;

                                        //    rectPhuongTienEdit.Y = rectPhuongTien.Y - (rectPhuongTien.Width - rectPhuongTien.Height) / 2;
                                        //    rectPhuongTienEdit.Height = rectPhuongTien.Height + (rectPhuongTien.Width - rectPhuongTien.Height);

                                        //    if (rectPhuongTienEdit.Y < 0)
                                        //    {
                                        //        rectPhuongTienEdit.Y = 0;
                                        //    }
                                        //    if (rectPhuongTienEdit.Y + rectPhuongTienEdit.Height > max_height)
                                        //    {
                                        //        rectPhuongTienEdit.Y = max_height - rectPhuongTienEdit.Height;
                                        //    }
                                        //}
                                        //else if (rectPhuongTien.Width < rectPhuongTien.Height)
                                        //{
                                        //    rectPhuongTienEdit.Y = rectPhuongTien.Y;
                                        //    rectPhuongTienEdit.Height = rectPhuongTien.Height;

                                        //    rectPhuongTienEdit.X = rectPhuongTien.X - (rectPhuongTien.Height - rectPhuongTien.Width) / 2;
                                        //    rectPhuongTienEdit.Width = rectPhuongTien.Width + (rectPhuongTien.Height - rectPhuongTien.Width);

                                        //    if (rectPhuongTienEdit.X < 0)
                                        //    {
                                        //        rectPhuongTienEdit.X = 0;
                                        //    }
                                        //    if (rectPhuongTienEdit.X + rectPhuongTienEdit.Width > max_width)
                                        //    {
                                        //        rectPhuongTienEdit.X = max_width - rectPhuongTienEdit.Width;
                                        //    }
                                        //}

                                        //LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropBienSo, rectBienSo);
                                        //LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropPhuongTien, rectPhuongTienEdit);
                                        #endregion

                                        #region Sử dụng AI python để lưu ảnh cropt Biển số & Phương tiện
                                        //// Ảnh cropt biển số & phương tiện từ Base64String của AI trả về
                                        //Bitmap plateImage = (Bitmap) GetImage(Convert.FromBase64String(listBSTraloi[i].plate_image));
                                        //Bitmap vehicleImage = (Bitmap)GetImage(Convert.FromBase64String(listBSTraloi[i].vehicle_type.vehicle_image));

                                        // Lưu ảnh cropt biển số & phương tiện từ Base64String của AI trả về
                                        //File.WriteAllBytes(pathAnhCropBienSo, Convert.FromBase64String(listBSTraloi[i].plate_image));
                                        //File.WriteAllBytes(pathAnhCropPhuongTien, Convert.FromBase64String(listBSTraloi[i].vehicle_type.vehicle_image));
                                        #endregion

                                        //bienSo = Fix_LD(bienSo);
                                        //bienSo = Fix_Province(bienSo);

                                        bool isBlackOnWhite = true;

                                        ObjectBS_ElasticSearch objectLuuES = new ObjectBS_ElasticSearch();

                                        objectLuuES.fileAnhGoc = anhChupYeuCauNDBS.pathAnhChup;
                                        objectLuuES.ngayGio = anhChupYeuCauNDBS.ngayGio;
                                        objectLuuES.CamID = anhChupYeuCauNDBS.CamID;
                                        objectLuuES.recGioiHan = recGioiHan;// vùng giới hạn nhân dạng biển số được đưa vào khi request tới AI NDBS

                                        objectLuuES.plateNumber = bienSo;

                                        objectLuuES.VehicleTypeByAI = VehicleTypeByAI;
                                        objectLuuES.VehicleType = loaiXe;

                                        objectLuuES.mauBien = maubien_int;
                                        //objectLuuES.mauXe = vehicleType_mauxe;
                                        //objectLuuES.dauduoi = vehicleType_dauduoi;

                                        objectLuuES.isBlackOnWhite = isBlackOnWhite;
                                        objectLuuES.recognizeTime = (int)tgNhanDang;
                                        objectLuuES.lyDoBoBienSo = "";

                                        objectLuuES.recBienSo = rectBienSo;
                                        objectLuuES.recPhuongTien = recLoaiXeTrungKhop;

                                        objectLuuES.pathImageBienSo = pathAnhCropBienSo;
                                        objectLuuES.pathImagePhuongTien = pathAnhCropPhuongTien;
                                        objectLuuES.pathImageToanCanh = pathAnhGoc;
                                        objectLuuES.pathImageToanCanhVeHinh = pathAnhVeHinh;
                                        objectLuuES.pathImageToanCanh2 = pathAnhTC2;

                                        objectLuuES.confidence = confidence;
                                        //objectLuuES.confidence_bs_format = confidence_bs_format;
                                        //objectLuuES.confidence_vehicletype = vehicleType_confidence;
                                        //objectLuuES.confidence_mx = vehicleType_confidence_mx;
                                        //objectLuuES.confidence_dauduoi = vehicleType_confidence_dauduoi;

                                        //objectLuuES.base64StringImgBienSo = plate_image;
                                        //objectLuuES.base64StringImgPhuongTien = vehicleType_vehicle_image;

                                        objectLuuES.chiTietJsonBienSoAI = traLoiFull_AI.listBienSos;
                                        objectLuuES.chiTietJsonLoaiXeAI = traLoiFull_AI.listLoaiXes;
                                        objectLuuES.traLoiFull_AI = JsonConvert.SerializeObject(traLoiFull_AI, Formatting.Indented);

                                        objectLuuES.countViPham = i + 1;

                                        // Đẩy thông tin biển số vào hàng đợi ConcurrentQueue và sử dụng backgroundworker để lưu vào CSDL
                                        hangDoiLuuES.Enqueue(objectLuuES);
                                        if (!SaveBSDatabaseWorker.IsBusy)
                                        {
                                            SaveBSDatabaseWorker.RunWorkerAsync();
                                        }
                                    }
                                }
                                #endregion

                                if (allowSyncImageToServer)
                                {
                                    List<string> strings = new List<string>();
                                    if (!string.IsNullOrEmpty(pathAnhGoc) && File.Exists(pathAnhGoc))
                                        strings.Add(pathAnhGoc);
                                    if (!string.IsNullOrEmpty(pathAnhTC2) && File.Exists(pathAnhTC2))
                                        strings.Add(pathAnhTC2);
                                    if (!string.IsNullOrEmpty(pathAnhVeHinh) && File.Exists(pathAnhVeHinh))
                                        strings.Add(pathAnhVeHinh);

                                    if (strings.Count > 0)
                                        listFileToUpload.Enqueue(new FileUploadItem(strings));
                                }
                                
                            }
                        }
                    }
                    #endregion

                    LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " end NDBS, " + anhChupYeuCauNDBS.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                };
                Task task = new Task(myaction);
                task.Start();

                await task;

            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", NDBS error: " + ex.ToString());
            }
            finally
            {
                Interlocked.Decrement(ref numOfANPRTask);
            }
        }

        public Image GetImage(byte[] bytearray)
        {
            try
            {
                MemoryStream mem = new MemoryStream();
                mem.Write(bytearray, 0, bytearray.Length);
                Image image = Image.FromStream(mem);
                return image;
            }
            catch// (Exception ex)
            {
                //MessageBox.Show("An error occur while get image from byte array: " + ex.Message);
                return null;
            }
        }

        private void LuuAnhCropBienSo(Bitmap bmpAnhGoc, string pathAnhCropBienSo, Rectangle rectBienSo)
        {
            try
            {
                if (rectBienSo != null && rectBienSo != Rectangle.Empty)
                {
                    using (Bitmap _bmp = new Bitmap(bmpAnhGoc))
                    {
                        Bitmap bmpBienSo = MainForm.configs.CropImage(_bmp, rectBienSo);
                        if (bmpBienSo != null)
                        {
                            MainForm.configs.SaveImage(bmpBienSo, pathAnhCropBienSo);
                        }
                        _bmp.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuAnhCropBienSo: " + ex.ToString());
            }
        }
        private void TimLoaiXeTrungKhop(Rectangle recBS, List<RecAI> XeMayRecs, List<RecAI> XeConRecs, List<RecAI> XeTaiRecs, List<RecAI> XeKhachRecs, List<RecAI> XeContainerRecs, ref Rectangle recLoaiXe, ref string LoaiXeOto)
        {
            try
            {
                bool isOK = false;
                //tim voi xe may truoc           
                List<RecAI> recAIs = XeMayRecs;
                if (recAIs.Count > 0)
                {
                    for (int i = 0; i < recAIs.Count; i++)
                    {
                        Rectangle rec_phuongtien = new Rectangle(recAIs[i].rec_x, recAIs[i].rec_y, recAIs[i].rec_w, recAIs[i].rec_h);
                        if (rec_phuongtien.Contains(recBS))
                        {
                            recLoaiXe = rec_phuongtien;
                            LoaiXeOto = "motor";
                            isOK = true;
                            break;
                        }
                    }
                }

                if (isOK)
                {
                    return;
                }
                else//oto
                {
                    //check voi xe con
                    List<RecAI> recAIs_ = XeConRecs;
                    if (recAIs_.Count > 0)
                    {
                        for (int i = 0; i < recAIs_.Count; i++)
                        {
                            Rectangle rec_phuongtien = new Rectangle(recAIs_[i].rec_x, recAIs_[i].rec_y + (int)(recAIs_[i].rec_h * 0.3), recAIs_[i].rec_w, recAIs_[i].rec_h - (int)(recAIs_[i].rec_h * 0.3));
                            if (rec_phuongtien.Contains(recBS))
                            {
                                recLoaiXe = new Rectangle(recAIs_[i].rec_x, recAIs_[i].rec_y, recAIs_[i].rec_w, recAIs_[i].rec_h);
                                LoaiXeOto = "car";
                                isOK = true;
                                break;
                            }
                        }
                    }
                    if (isOK)
                    {
                        return;
                    }
                    else //check voi xe tai
                    {
                        List<RecAI> recAIs_xetai = XeTaiRecs;
                        if (recAIs_xetai.Count > 0)
                        {
                            for (int i = 0; i < recAIs_xetai.Count; i++)
                            {
                                Rectangle rec_phuongtien = new Rectangle(recAIs_xetai[i].rec_x, recAIs_xetai[i].rec_y + (int)(recAIs_xetai[i].rec_h * 0.3), recAIs_xetai[i].rec_w, recAIs_xetai[i].rec_h - (int)(recAIs_xetai[i].rec_h * 0.3));
                                if (rec_phuongtien.Contains(recBS))
                                {
                                    recLoaiXe = new Rectangle(recAIs_xetai[i].rec_x, recAIs_xetai[i].rec_y, recAIs_xetai[i].rec_w, recAIs_xetai[i].rec_h);
                                    LoaiXeOto = "truck";
                                    isOK = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (isOK)
                    {
                        return;
                    }
                    else //check voi xe khach
                    {
                        List<RecAI> recAIs_xekhach = XeKhachRecs;
                        if (recAIs_xekhach.Count > 0)
                        {
                            for (int i = 0; i < recAIs_xekhach.Count; i++)
                            {
                                Rectangle rec_phuongtien = new Rectangle(recAIs_xekhach[i].rec_x, recAIs_xekhach[i].rec_y + (int)(recAIs_xekhach[i].rec_h * 0.3), recAIs_xekhach[i].rec_w, recAIs_xekhach[i].rec_h - (int)(recAIs_xekhach[i].rec_h * 0.3));
                                if (rec_phuongtien.Contains(recBS))
                                {
                                    recLoaiXe = new Rectangle(recAIs_xekhach[i].rec_x, recAIs_xekhach[i].rec_y, recAIs_xekhach[i].rec_w, recAIs_xekhach[i].rec_h);
                                    LoaiXeOto = "bus";
                                    isOK = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (isOK)
                    {
                        return;
                    }
                    else //check voi xe Cont
                    {
                        List<RecAI> recAIs_Cont = XeContainerRecs;
                        if (recAIs_Cont.Count > 0)
                        {
                            for (int i = 0; i < recAIs_Cont.Count; i++)
                            {
                                Rectangle rec_phuongtien = new Rectangle(recAIs_Cont[i].rec_x, recAIs_Cont[i].rec_y + (int)(recAIs_Cont[i].rec_h * 0.3), recAIs_Cont[i].rec_w, recAIs_Cont[i].rec_h - (int)(recAIs_Cont[i].rec_h * 0.3));
                                if (rec_phuongtien.Contains(recBS))
                                {
                                    recLoaiXe = new Rectangle(recAIs_Cont[i].rec_x, recAIs_Cont[i].rec_y, recAIs_Cont[i].rec_w, recAIs_Cont[i].rec_h);
                                    LoaiXeOto = "container";
                                    isOK = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("TimLoaiXeTrungKhop " + ex.ToString());
            }
        }
        private void LuuAnhTCVeHinhBS(Bitmap bmpAnhGoc, string pathAnhVeHinh, List<BienSoAI> listBienSos)
        {
            try
            {
                Font arialFont = new Font("Arial", 20);
                Pen penRed = new Pen(Color.Red, 2);
                Pen penYelloư = new Pen(Color.Yellow, 2);

                //List<BienSoAI> listBienSos = traLoiFull_AI.listBienSos;
                List<Rectangle> listRecs = new List<Rectangle>();

                if (listBienSos.Count > 0)
                {
                    using (Bitmap _bmp = new Bitmap(bmpAnhGoc))
                    {
                        using (Graphics g = Graphics.FromImage(_bmp))
                        {
                            for (int i = 0; i < listBienSos.Count; i++)
                            {
                                Rectangle rec = new Rectangle(listBienSos[i].rec_x, listBienSos[i].rec_y, listBienSos[i].rec_w, listBienSos[i].rec_h);
                                listRecs.Add(rec);

                                string bienSo_ = listBienSos[i].bienso;
                                if (bienSo_ != "")
                                {
                                    g.DrawString(bienSo_, arialFont, Brushes.Yellow, rec.X, rec.Y - 30);
                                }
                            }

                            if (listRecs.Count > 0)
                            {
                                Rectangle[] recs = listRecs.ToArray();
                                g.DrawRectangles(penYelloư, recs);
                            }
                            g.Dispose();
                        }

                        MainForm.configs.SaveImage(_bmp, pathAnhVeHinh);
                        _bmp.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", VeBienSoLenAnh" + ex.ToString());
            }
        }

        private void SaveESTimer_Tick(object sender, EventArgs e)
        {
            if (!SaveBSDatabaseWorker.IsBusy)
                SaveBSDatabaseWorker.RunWorkerAsync();
        }

        private void SaveBSDatabaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                if (hangDoiLuuES.Count > 0)
                {
                    try
                    {
                        ObjectBS_ElasticSearch objectLuuES = null;
                        if (hangDoiLuuES.TryDequeue(out objectLuuES))
                        {
                            XuLyThongTinBS(objectLuuES);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", SaveBSDatabaseWorker: " + ex.ToString());
                    }
                }
            }
        }

        private void XuLyThongTinBS(ObjectBS_ElasticSearch objectLuuES)
        {
            try
            {
                if (objectLuuES != null)
                {
                    DateTime ngayGio = objectLuuES.ngayGio;

                    #region Đọc các giá trị từ Object ra
                    BienSoLuuES bsLuuES = new BienSoLuuES();
                    bsLuuES.CamID = objectLuuES.CamID;
                    bsLuuES.EventDateTime = ngayGio.ToString("yyyy-MM-dd") + "T" + ngayGio.ToString("HH:mm:ss.fffffff") + $"+0{StaticPool.UTCTime}:00";
                    bsLuuES.PlateNumber = objectLuuES.plateNumber;
                   
                    bsLuuES.VehicleTypeByAI = objectLuuES.VehicleTypeByAI; //LoaiXeOto = "";
                    bsLuuES.VehicleType = objectLuuES.VehicleType;

                    bsLuuES.MauBien = objectLuuES.mauBien;
                    bsLuuES.MauXe = objectLuuES.mauXe;
                    bsLuuES.DauXeDuoiXe = objectLuuES.dauduoi;

                    bsLuuES.LogoXe = 0;     // chưa có
                    bsLuuES.TocDoXe = 0;    // chưa có

                    bsLuuES.PathImageBienSo = objectLuuES.pathImageBienSo;
                    bsLuuES.PathImagePhuongTien = objectLuuES.pathImagePhuongTien;
                    bsLuuES.PathImageToanCanh = objectLuuES.pathImageToanCanh;
                    bsLuuES.PathImageToanCanh2 = objectLuuES.pathImageToanCanh2;
                    bsLuuES.PathImageToanCanhVeHinh = objectLuuES.pathImageToanCanhVeHinh;

                    bsLuuES.RecBienSo = objectLuuES.recBienSo.X + ";" + objectLuuES.recBienSo.Y + ";" + objectLuuES.recBienSo.Width + ";" + objectLuuES.recBienSo.Height;
                    bsLuuES.RecPhuongTien = objectLuuES.recPhuongTien.X + ";" + objectLuuES.recPhuongTien.Y + ";" + objectLuuES.recPhuongTien.Width + ";" + objectLuuES.recPhuongTien.Height;

                    bsLuuES.IsDungDinhDangBS = false;
                    bsLuuES.XacNhanXoa = false;
                    bsLuuES.LyDoBoBienSo = "";
                    bsLuuES.IsDoiChieuThanhCong = false; // Kiểm tra có trong danh sách ĐEN / VIP

                    bsLuuES.IDDoiTuong = 0;
                    bsLuuES.HoTenDoiTuong = objectLuuES.tenDoiTuong + "";
                    bsLuuES.DiaChiDoiTuong = "";
                    bsLuuES.GhiChuDoiTuong = objectLuuES.ghiChu + "";
                    bsLuuES.CanBoLienHe = "";
                    bsLuuES.ChucVu = "";
                    bsLuuES.DonVi = "";
                    bsLuuES.DienThoai = "";
                    bsLuuES.NamSinhDoiTuong = "";
                    bsLuuES.BietDanhDoiTuong = "";
                    bsLuuES.VuViec = "";

                    bsLuuES.MaSoDiemGS = ChanelIDCamView100;
                    bsLuuES.MaSoHuongGS = hieuUngAIs.maSoHuongGS;

                    bsLuuES.ViTri = tenCameras; // currentDiemGS.TenDiemGS; 
                    bsLuuES.KinhDo = KinhDo;
                    bsLuuES.ViDo = ViDo;

                    bsLuuES.IPMay = MainForm.configs.ipMayTinh;

                    bsLuuES.Confidence = objectLuuES.confidence;
                    bsLuuES.Confidence_bs_format = objectLuuES.confidence_bs_format;
                    bsLuuES.Confidence_mau_xe = objectLuuES.confidence_mx;
                    bsLuuES.Confidence_loai_xe = objectLuuES.confidence_vehicletype;
                    bsLuuES.Confidence_dau_duoi = objectLuuES.confidence_dauduoi;
                    bsLuuES.RecGioiHan = objectLuuES.recGioiHan.X + ";" + objectLuuES.recGioiHan.Y + ";" + objectLuuES.recGioiHan.Width + ";" + objectLuuES.recGioiHan.Height;

                    bsLuuES.RecognizeTime = objectLuuES.recognizeTime;
                    bsLuuES.ReCheckAIBB = 0;

                    bsLuuES.Base64StringImgBienSo = "";     // objectLuuES.base64StringImgBienSo;
                    bsLuuES.Base64StringImgPhuongTien = ""; // objectLuuES.base64StringImgPhuongTien;
                    #endregion

                    #region Kiểm tra biển số đen, biển số đặc biệt
                    if (bsLuuES.PlateNumber != "" && MainForm.configs.vehicles.Count > 0)
                    {
                        foreach (Vehicle vehicleCheck in MainForm.configs.vehicles)
                        {
                            if ((vehicleCheck.Status == 0) && (vehicleCheck.PlateNumber == bsLuuES.PlateNumber))
                            {
                                bsLuuES.IsDoiChieuThanhCong = true;

                                bsLuuES.IDDoiTuong = (int)vehicleCheck.ID;
                                bsLuuES.HoTenDoiTuong = vehicleCheck.OwnerName;
                                bsLuuES.DiaChiDoiTuong = vehicleCheck.OwnerAddress;
                                bsLuuES.GhiChuDoiTuong = vehicleCheck.VehicleDetailInfo;
                                bsLuuES.CanBoLienHe = vehicleCheck.DonViTruyTim;
                                bsLuuES.ChucVu = "";
                                bsLuuES.DonVi = vehicleCheck.DonViTruyTim;
                                bsLuuES.DienThoai = "";
                                bsLuuES.NamSinhDoiTuong = "";
                                bsLuuES.BietDanhDoiTuong = "";
                                bsLuuES.VuViec = "";

                                bsLuuES.RegVehicleID = (int)vehicleCheck.ID;
                                bsLuuES.RegVehicleType = vehicleCheck.VehicleType;
                                bsLuuES.RegVehicleColor = vehicleCheck.VehicleColor;
                                bsLuuES.RegVehicleBrand = vehicleCheck.VehicleBrand;
                                bsLuuES.RegVehicleModel = vehicleCheck.VehicleModel;
                                bsLuuES.RegVehicleGroup = vehicleCheck.VehicleGroup;
                                bsLuuES.RegVehicleDetailInfo = vehicleCheck.VehicleDetailInfo;
                                bsLuuES.RegOwnerCode = vehicleCheck.OwnerCode;
                                bsLuuES.RegOwnerName = vehicleCheck.OwnerName;
                                bsLuuES.RegOwnerBirthday = vehicleCheck.OwnerBirthday.ToString("yyyy-MM-dd") + "T" + vehicleCheck.OwnerBirthday.ToString("HH:mm:ss.fffffff") + $"+0{StaticPool.UTCTime}:00";
                                bsLuuES.RegOwnerSex = vehicleCheck.OwnerSex;
                                bsLuuES.RegOwnerPhone = vehicleCheck.OwnerPhone;
                                bsLuuES.RegOwnerAddress = vehicleCheck.OwnerAddress;
                                bsLuuES.RegOwnerGroup = vehicleCheck.OwnerGroup;
                                bsLuuES.RegOwnerCompany = vehicleCheck.OwnerCompany;
                                bsLuuES.RegOwnerDepartment = vehicleCheck.OwnerDepartment;
                                bsLuuES.RegOwnerDetailInfo = vehicleCheck.OwnerDetailInfo;
                                bsLuuES.RegNhom = vehicleCheck.Nhom;
                                bsLuuES.RegNgayPhatLenhTim = vehicleCheck.DatePhatLenhTruyTim.ToString("yyyy-MM-dd") + "T" + vehicleCheck.DatePhatLenhTruyTim.ToString("HH:mm:ss.fffffff") + $"+0{StaticPool.UTCTime}:00";
                                bsLuuES.RegDonViTruyTim = vehicleCheck.DonViTruyTim;
                                bsLuuES.RegLyDoTruyTim = vehicleCheck.LyDoTruyTim;
                                bsLuuES.RegDonViCanCanhBao = vehicleCheck.DonViCanCanhBao;
                                bsLuuES.RegBlackList = (int)vehicleCheck.BlackList;
                                bsLuuES.RegBlackListGroupName = vehicleCheck.BlackListGroupName;
                                bsLuuES.RegWhiteList = (int)vehicleCheck.WhiteList;
                                bsLuuES.RegWhiteListGroupName = vehicleCheck.WhiteListGroupName;
                                bsLuuES.RegStatus = (int)vehicleCheck.Status;
                                bsLuuES.RegDescription = vehicleCheck.Description;


                                //Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, objectLuuES.fileAnhGoc + ".mp4"));
                                break;
                            }
                        }
                    }
                    #endregion

                    #region Check biển số lưu
                    bool isLuuBienSo = false;

                    if (bsLuuES.PlateNumber == "")
                    {
                        // Không lưu biển số rỗng
                        isLuuBienSo = false;
                        bsLuuES.XacNhanXoa = true;
                        bsLuuES.LyDoBoBienSo = "bien so khong co";

                    }
                    else if (bsLuuES.PlateNumber.Length < 3)
                    {
                        // Không lưu biển số chỉ có 1, 2 ký tự
                        isLuuBienSo = false;
                        bsLuuES.XacNhanXoa = true;
                        bsLuuES.LyDoBoBienSo = "bien so co do dai < 3";
                    }
                    else
                    {
                        //bool isDungFormat_BienSo = MainForm.configs.IsLicensePlateNumber(bsLuuES.PlateNumber);
                        string vehicleCheckByFormatLicensePlate = MainForm.configs.IsLicensePlateNumberWithVehicleTyoe(bsLuuES.PlateNumber);
                        bool isDungFormat_BienSo = false;

                        if ((DanhSachBienSoOkGanNhat.Count > 0) && (DanhSachBienSoOkGanNhat.ContainsKey(bsLuuES.PlateNumber)))
                        {
                            // Xe có trong danh sách xe gần nhất => lưu xóa tạm
                            isLuuBienSo = true;
                            bsLuuES.XacNhanXoa = true;
                            bsLuuES.LyDoBoBienSo = "biển xe lập lại";
                            //cap nhat ngay giờ mới vào biển số
                            DanhSachBienSoOkGanNhat[bsLuuES.PlateNumber] = DateTime.Now;
                        }
                        else
                        {
                            // Danh sách xe gần nhất chưa có gì hoặc xe không có trong danh sách xe gần nhất thì thêm xe vào danh sách
                            DanhSachBienSoOkGanNhat.TryAdd(bsLuuES.PlateNumber, DateTime.Now);

                            if (vehicleCheckByFormatLicensePlate == "" && !MainForm.configs.oemInfo.Contains("phi"))
                            {
                                // nếu không đúng format biển số => lưu xóa tạm
                                isLuuBienSo = true;
                                bsLuuES.XacNhanXoa = true;
                                bsLuuES.LyDoBoBienSo = "sai định dạng biển số";
                            }
                            else
                            {
                                bool isDoiChieuFormatBSoVoiLoaiPT = false;
                                if (!isDoiChieuFormatBSoVoiLoaiPT)
                                {
                                    isLuuBienSo = true;
                                    bsLuuES.XacNhanXoa = false;
                                    bsLuuES.LyDoBoBienSo = "";
                                    isDungFormat_BienSo = true;
                                }
                                else
                                {
                                    if (bsLuuES.VehicleTypeByAI == "")
                                    {
                                        // nếu AI không xác định được loại xe thì 
                                        // coi là đúng format biển số => lưu chính thức
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;
                                    }
                                    else if (bsLuuES.VehicleTypeByAI == "motor" && vehicleCheckByFormatLicensePlate.Contains("motor"))
                                    {
                                        // nếu AI xác định là motor và check định dạng biển số có chứa 'motor'
                                        // thì đúng định dạng xe máy
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;

                                    }
                                    else if ((bsLuuES.VehicleTypeByAI == "car" || bsLuuES.VehicleTypeByAI == "truck" || bsLuuES.VehicleTypeByAI == "bus" || bsLuuES.VehicleTypeByAI == "container") && vehicleCheckByFormatLicensePlate.Contains("car"))
                                    {
                                        // nếu AI xác định là car, truck,  bus và check định dạng biển số có chứa 'car'
                                        // thì đúng định dạng ô tô
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;
                                    }
                                    else
                                    {
                                        // nếu đúng format biển số => lưu chính thức
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = true;
                                        bsLuuES.LyDoBoBienSo = "đúng định dạng biển số, nhưng không khớp với loại phương tiện";
                                        isDungFormat_BienSo = true;
                                    }
                                }


                            }
                        }

                        bsLuuES.IsDungDinhDangBS = isDungFormat_BienSo;

                    }
                    #endregion

                    if (isLuuBienSo)
                    {
                        string MauXe = "";
                        string DauXeDuoiXe = "";
                        if (MainForm.configs.isNhanDienMauXe && objectLuuES.VehicleTypeByAI == "car" || objectLuuES.VehicleTypeByAI == "bus" || objectLuuES.VehicleTypeByAI == "truck" || objectLuuES.VehicleTypeByAI == "container")
                        {
                            NhanDangMauXe_DauDuoi(objectLuuES.pathImagePhuongTien, ref MauXe, ref DauXeDuoiXe);

                            bsLuuES.MauXe = MauXe;
                            bsLuuES.DauXeDuoiXe = DauXeDuoiXe;
                            Configuration.logger.Information("MauXe " + MauXe + "  DauXeDuoiXe " + DauXeDuoiXe);
                        }
                        string idElasticBienSo = "";

                        LuuBienSoVaoElasticSearch(bsLuuES, ref idElasticBienSo, ngayGio);

                        TaoEventRaMainForm(objectLuuES.chiTietJsonBienSoAI, bsLuuES, idElasticBienSo, ngayGio, objectLuuES.recPhuongTien);
                    }
                }
                else
                {
                    LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuThongTinBS error: " + "objectLuuSQL is NULL");
                }
            }
            catch (Exception ex)
            {
                //if (ex.ToString().Contains("Object reference not set to an instance of an object") || ex.ToString().Contains("Index was outside the bounds of the array"))
                //{
                //    countLoiObject++;
                //}

                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuThongTinBS error: " + ex.ToString());
            }
        }
        private void NhanDangMauXe_DauDuoi(string pathAnhLoaiXe, ref string MauXe, ref string DauXeDuoiXe)
        {
            try
            {
                MauXe = "";
                DauXeDuoiXe = "";
                if (pathAnhLoaiXe != "" && File.Exists(pathAnhLoaiXe))
                {
                    string diaChiAPI = "http://" + MainForm.configs.apiBienSoIP + ":" + MainForm.configs.apiBienSoPort.ToString();
                    var client = new RestSharp.RestClient(diaChiAPI);

                    client.Timeout = 60000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangBienSoAI" + (apiIndex + 10).ToString(),
                        Method = RestSharp.Method.POST
                    };
                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();
                    ttRequet.fileanh = pathAnhLoaiXe;

                    ttRequet.modexuly = 4;

                    request.AddJsonBody(ttRequet);

                    var responseMauXe = client.Execute(request);


                    if (responseMauXe.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string retStr = responseMauXe.Content;

                        if (retStr != "" && retStr.Length > 3)
                        {
                            TraLoiFull_AI_BS traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_BS>(retStr);
                            //List<BienSoAI> listTraloi = traLoiFull_AI.listBienSos;
                            List<LoaiXeAI> listLoaiXe = traLoiFull_AI.listLoaiXes;

                            if (listLoaiXe != null && listLoaiXe.Count > 0)
                            {
                                for (int j = 0; j < listLoaiXe.Count; j++)
                                {
                                    MauXe = listLoaiXe[j].mauxe;
                                    DauXeDuoiXe = listLoaiXe[j].dauduoi;
                                    break;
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
        private void TaoEventRaMainForm(List<BienSoAI> chiTietJsonBienSoAI, BienSoLuuES biensoluu, string idElasticBienSo, DateTime ngayGio, Rectangle recPhuongTien)
        {
            try
            {
                List<KetQuaObjectAI> listKQBienSos = new List<KetQuaObjectAI>();
                KetQuaObjectAI kqBienSo = new KetQuaObjectAI();

                kqBienSo.idElasticBienSo = idElasticBienSo;
                kqBienSo.IndexCam = biensoluu.CamID;
                kqBienSo.TenCam = biensoluu.ViTri;//currentCamera.TextOverlay /*+ " - " + biensoluu.PlateNumber*/;
                kqBienSo.MaSoDiemGS = biensoluu.MaSoDiemGS;
                kqBienSo.KinhDo = KinhDo.ToString();
                kqBienSo.ViDo = ViDo.ToString();
                Console.WriteLine("KinhDo: " + KinhDo.ToString() + " - ViDo: " + ViDo.ToString());
                kqBienSo.IpMayXuLy = biensoluu.IPMay;

                kqBienSo.BienSo = biensoluu.PlateNumber;
                kqBienSo.EventDateTime = ngayGio;
                //kqBienSo.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                kqBienSo.IsDoiChieuOK = biensoluu.IsDoiChieuThanhCong;
                //kqKhuonMat.IDEvent = idEvent;
                kqBienSo.LoaiBaoCao = "bien_so";
                kqBienSo.TenDoiTuong = biensoluu.PlateNumber;
                if (biensoluu.HoTenDoiTuong != "")
                {
                    //kqKhuonMat.TenDoiTuong = biensoluu.PlateNumber + " " + HoTenDoiTuong;
                    kqBienSo.TenDoiTuong = biensoluu.HoTenDoiTuong;
                }
                kqBienSo.LoaiXeByAI = biensoluu.VehicleTypeByAI;
                kqBienSo.MauBien = biensoluu.MauBien;
                kqBienSo.LoaiXe = biensoluu.VehicleType;
                kqBienSo.MauXe = biensoluu.MauXe;

                kqBienSo.FileAnhTrungKhop = "";
                kqBienSo.IdDoiTuong = biensoluu.IDDoiTuong;
                //kqKhuonMat.dacdiemKM = kmtd.listDacDiemKM[i];
                kqBienSo.FileAnh = "";

                kqBienSo.PathImageAIObj = biensoluu.PathImageBienSo;
                kqBienSo.PathImagePhuongTien = biensoluu.PathImagePhuongTien;
                kqBienSo.PathImageToanCanh = biensoluu.PathImageToanCanh;
                kqBienSo.PathImageToanCanh2 = biensoluu.PathImageToanCanh2;

                kqBienSo.FaceRecX = recPhuongTien.X;
                kqBienSo.FaceRecY = recPhuongTien.Y;
                kqBienSo.FaceRecWidth = recPhuongTien.Width;
                kqBienSo.FaceRecHeight = recPhuongTien.Height;

                kqBienSo.PathImageToanCanhVeHinh = biensoluu.PathImageToanCanhVeHinh;

                if (MainForm.configs.isSendBuffer)
                {
                    if (File.Exists(biensoluu.PathImagePhuongTien))
                    {
                        //kqBienSo.PathImageAIObjBuffer = File.ReadAllBytes(biensoluu.PathImagePhuongTien);
                    }
                    else if (File.Exists(biensoluu.PathImageBienSo))
                    {
                        //kqBienSo.PathImageAIObjBuffer = File.ReadAllBytes(biensoluu.PathImageBienSo);
                    }
                }
                
                kqBienSo.ChiTietJsonBienSoAI = chiTietJsonBienSoAI;
                kqBienSo.IsMoCua = false;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                kqBienSo.DonViTruyTim = biensoluu.DonVi;
                kqBienSo.GhiChuBienSoDen = biensoluu.GhiChuDoiTuong;

                if (biensoluu.RecPhuongTien.Length > 6 && biensoluu.RecPhuongTien.Contains(";"))
                {
                    string[] recLoaiXe_split = biensoluu.RecPhuongTien.Split(';');
                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                    int.TryParse(recLoaiXe_split[0], out rec_x);
                    int.TryParse(recLoaiXe_split[1], out rec_y);
                    int.TryParse(recLoaiXe_split[2], out rec_w);
                    int.TryParse(recLoaiXe_split[3], out rec_h);
                    kqBienSo.RecPhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                }
                if (biensoluu.RecBienSo.Length > 6 && biensoluu.RecBienSo.Contains(";"))
                {
                    string[] recBienSo_split = biensoluu.RecBienSo.Split(';');
                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                    int.TryParse(recBienSo_split[0], out rec_x);
                    int.TryParse(recBienSo_split[1], out rec_y);
                    int.TryParse(recBienSo_split[2], out rec_w);
                    int.TryParse(recBienSo_split[3], out rec_h);
                    kqBienSo.RecBienSo = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                }


                //var client = new RestClient("http://localhost:3500");
                //var request = new RestRequest("upload", Method.POST);
                //request.AlwaysMultipartFormData = true;
                //request.AddHeader("Content-Type", "multipart/form-data");

                ////request.AddQueryParameter("key", "FielAnh");
                //if (kqBienSo.PathImageAIObj!="")
                //    request.AddFile("AnhObject_"+DateTime.Now.ToString("yyyyMMdd_HHmmssfff"), kqBienSo.PathImageAIObj);

                //if (kqBienSo.PathImageToanCanh != "")
                //    request.AddFile("AnhTC_" + DateTime.Now.ToString("YYYYMMDD_HHmmssfff"), kqBienSo.PathImageToanCanh);

                //if (kqBienSo.PathImageToanCanhVeHinh != "")
                //    request.AddFile("AnhTCVH_" + DateTime.Now.ToString("YYYYMMDD_HHmmssfff"), kqBienSo.PathImageToanCanhVeHinh);

                //var response = client.Execute(request);


                listKQBienSos.Add(kqBienSo);
                if (!biensoluu.XacNhanXoa && NhanDangBSCompleteEvent != null)
                {
                    //HienThiBSLenGiaoDien(listKQBienSos);
                    NhanDangBSCompleteEvent(this, listKQBienSos);
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuBienSoLienTuc error: " + ex.ToString());
                //MessageBox.Show(ex.ToString());
            }
        }

        private void LuuBienSoVaoElasticSearch(BienSoLuuES biensoluu, ref string idElasticBienSo, DateTime ngayGio)
        {
            try
            {
                #region Luu vao elasticsearch
                string tenBangHangThang = "tbleventbs_" + ngayGio.ToString("yyyy_MM");
                LogInfo_Debug("Start lưu biển số vào Elastic : " + biensoluu.PlateNumber.ToString() + " , - " + tenBangHangThang);
                if (!MainForm.configs.clientES.Indices.Exists(tenBangHangThang).Exists)
                {
                    MainForm.configs.clientES.Indices.Create(tenBangHangThang, c => c
                         .Map<BienSoLuuES2>(m => m.AutoMap())
                     );
                }

                //var response = client.Index(tweet, idx => idx.Index("mytweetindex")); //or specify index via settings.DefaultIndex("mytweetindex");
                //MessageBox.Show(response.ToString());
                // returns a Task<IndexResponse>
                //// Or, in an async-context
                //var response = await client.IndexAsync(tweet, idx => idx.Index("mytweetindex")); // awaits a Task<IndexResponse>

                var response = MainForm.configs.clientES.IndexAsync(biensoluu, idx => idx.Index(tenBangHangThang));
                LogInfo_Debug("Lưu biển số vào Elastic : " + biensoluu.PlateNumber.ToString() + "--- Response:" + response.Result.ToString());

                #region Đẩy vào hàng chờ ftp
                if (allowSyncImageToServer)
                {
                    List<string> strings = new List<string>();
                    if (!string.IsNullOrEmpty(biensoluu.PathImageBienSo) && File.Exists(biensoluu.PathImageBienSo))
                        strings.Add(biensoluu.PathImageBienSo);
                    if (!string.IsNullOrEmpty(biensoluu.PathImagePhuongTien) && File.Exists(biensoluu.PathImagePhuongTien))
                        strings.Add(biensoluu.PathImagePhuongTien);

                    //if (!string.IsNullOrEmpty(biensoluu.PathImageToanCanh) && File.Exists(biensoluu.PathImageToanCanh))
                    //    strings.Add(biensoluu.PathImageToanCanh);
                    //if (!string.IsNullOrEmpty(biensoluu.PathImageToanCanh2) && File.Exists(biensoluu.PathImageToanCanh2))
                    //    strings.Add(biensoluu.PathImageToanCanh2);
                    //if (!string.IsNullOrEmpty(biensoluu.PathImageToanCanhVeHinh) && File.Exists(biensoluu.PathImageToanCanhVeHinh))
                    //    strings.Add(biensoluu.PathImageToanCanhVeHinh);

                    if (strings.Count > 0)
                        listFileToUpload.Enqueue(new FileUploadItem(strings));
                }
                #endregion

                idElasticBienSo = response.Result.Id;
                #endregion
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuBienSoLienTuc error: " + ex.ToString());
                //MessageBox.Show(ex.ToString());
            }
        }

        #endregion

        #region Task nhan dang khuon mat
        private int numOfFaceTask = 0;
        private async Task NhanDangKhuonMat(AnhChupNhanDang anhChupYeuCauNDKM)
        {
            try
            {
                Action myaction = () =>
                {
                    if (!StaticPool.prepareToRestartOrShutdown && File.Exists(anhChupYeuCauNDKM.pathAnhChup))
                    {
                        Interlocked.Increment(ref numOfFaceTask);
                        //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " start NDKM, " + anhChupYeuCauNDKM.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                        List<KetQuaObjectAI> listKQKhuonMats = new List<KetQuaObjectAI>();

                        #region Send request to FaceServer
                        string diaChiAPI = "http://" + MainForm.configs.apiFaceIP + ":" + MainForm.configs.apiFacePort.ToString();
                        if(hieuUngAIs.isChayAiKM2)
                            diaChiAPI = "http://" + MainForm.configs.apiFaceIP + ":" + (MainForm.configs.apiFacePort + 1).ToString();

                        var client = new RestSharp.RestClient(diaChiAPI);
                        client.Timeout = 5000;

                        var request = new RestSharp.RestRequest
                        {
                            Resource = "/NhanDangKhuonMatAI" + apiIndex.ToString(),
                            Method = RestSharp.Method.POST
                        };
                        //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                        //request.RequestFormat = DataFormat.Json;
                        string fileAnh = anhChupYeuCauNDKM.pathAnhChup;
                        string tencam = tenCameras;
                        string diaDiem = currentCamera.LaneLocation;
                        double scorelimit = MainForm.configs.diemDoiChieuGH;
                        int nguongChonTrackbarDoiChieu = MainForm.configs.nguongChonTrackbarDoiChieu;
                        //Nếu có giới hạn theo camera thì tính điểm theo giới hạn thì tính toán lại socrelimit
                        if (hieuUngAIs.nguongChonTrackbarDoiChieu > 0)
                        {
                            nguongChonTrackbarDoiChieu = hieuUngAIs.nguongChonTrackbarDoiChieu;
                            scorelimit = (nguongChonTrackbarDoiChieu * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
                        }

                        //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " scorelimit = " + scorelimit.ToString());

                        ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
                        ttRequet.input_img_path = fileAnh;
                        ttRequet.output_img_path = fileAnh;
                        ttRequet.cam_name = tencam;
                        ttRequet.cam_location = diaDiem;
                        ttRequet.cam_group_name = "";
                        ttRequet.max_result = 1;
                        ttRequet.min_score = scorelimit;
                        ttRequet.face_w_min = currentCamera.MinFaceWidth;
                        ttRequet.face_w_max = currentCamera.MaxFaceWidth;
                        ttRequet.face_h_min = currentCamera.MinFaceHeight;
                        ttRequet.face_h_max = currentCamera.MaxFaceHeight;
                        ttRequet.faceAI_mode = 1;
                        ttRequet.save_database = 1; // Luu du lieu nhan dang vao luon Elastis Search

                        request.AddJsonBody(ttRequet);
                        if (File.Exists(fileAnh))
                        {
                            // Gửi Request tới server nhận dạng khuôn mặt
                            var response = client.Execute(request);

                            #endregion

                            #region Xử lý Response
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                if (response.Content != "" && response.Content.Length > 3)
                                {
                                    //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", response.Content = " + response.Content);

                                    // List đối tượng trong kết quả trả về từ server AI Face
                                    // Cắt ảnh khuôn mặt và vector đặc trưng khuôn mặt được thực hiện luôn bởi Server AI Face
                                    List<ObjectResponseAIFace> objResponseAIFace = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);

                                    if (objResponseAIFace.Count > 0)
                                    {
                                        List<string> listFtpFiles = new List<string>();
                                        listFileCoDuLieu_KMs.TryAdd(fileAnh, fileAnh);

                                        #region Get face result để tạo ra chuổi JSON
                                        List<Rectangle> listRecs = new List<Rectangle>();
                                        List<ObjectChiTietJson> listChiTietJson = new List<ObjectChiTietJson>();

                                        for (int i = 0; i < objResponseAIFace.Count; i++)
                                        {
                                            if (StaticPool.prepareToRestartOrShutdown)
                                                break;

                                            ObjectChiTietJson objectChiTietJson = new ObjectChiTietJson();
                                            objectChiTietJson.facex = objResponseAIFace[i].x;
                                            objectChiTietJson.facey = objResponseAIFace[i].y;
                                            objectChiTietJson.facew = objResponseAIFace[i].w;
                                            objectChiTietJson.faceh = objResponseAIFace[i].h;
                                            objectChiTietJson.scoreDetect = objResponseAIFace[i].detection_score;
                                            objectChiTietJson.gioitinh = objResponseAIFace[i].sex;
                                            objectChiTietJson.tuoi = objResponseAIFace[i].age;

                                            if (objResponseAIFace[i].identificationResults.Count > 0)
                                            {
                                                IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                                                Int64 face_id = -1;
                                                Int64.TryParse(identificationResult.face_id, out face_id);

                                                objectChiTietJson.idNhanVien = face_id;
                                                objectChiTietJson.tenNhanvien = identificationResult.face_name;
                                                objectChiTietJson.scoreDoiChieu = identificationResult.recognition_score;

                                                //bieuhieu = "";
                                                //chungtoc = "";
                                                //khautrang = "";
                                                //deokinh = "";
                                                //giamao = false;
                                            }

                                            Rectangle rec = new Rectangle(objResponseAIFace[i].x, objResponseAIFace[i].y, objResponseAIFace[i].w, objResponseAIFace[i].h);
                                            listRecs.Add(rec);
                                            listChiTietJson.Add(objectChiTietJson);
                                        }

                                        // Convert các list ra chuỗi Json
                                        string listRecSQL = "";
                                        string ChiTietJsonLuuSQL = "";

                                        if (listRecs.Count > 0)
                                        {
                                            listRecSQL = JsonConvert.SerializeObject(listRecs, Formatting.Indented);
                                        }
                                        if (listChiTietJson.Count > 0)
                                        {
                                            ChiTietJsonLuuSQL = JsonConvert.SerializeObject(listChiTietJson, Formatting.Indented);
                                        }

                                        #endregion

                                        string pathAnhGoc = fileAnh;
                                        string pathAnhVeHinh = pathAnhGoc + string.Format(".VeHinhKM.jpg");

                                        if (!StaticPool.prepareToRestartOrShutdown)
                                        {
                                            #region Đối chiếu với danh sách đối tượng và lưu vào CSDL
                                            for (int i = 0; i < objResponseAIFace.Count; i++)
                                            {
                                                #region Lấy các thông tin để lưu vào CSDL & đồng thời đối chiếu với danh sách đối tượng

                                                int x_ = (objResponseAIFace[i].x);
                                                int y_ = (objResponseAIFace[i].y);
                                                int w_ = (objResponseAIFace[i].w);
                                                int h_ = (objResponseAIFace[i].h);
                                                string fileAnhKM = objResponseAIFace[i].face_img_path + "KM.jpg";
                                                double scoreDetectFace = objResponseAIFace[i].detection_score;
                                                double scoreNhanDang = 0;
                                                string gioitinh = objResponseAIFace[i].sex;
                                                int tuoi = objResponseAIFace[i].age;
                                                bool isMatTrucDien = false;
                                                bool isTiepTuc = true;

                                                //lưu vào SQL 
                                                bool isDoiChieuThanhCong = false;
                                                double diemDoiChieu = 0;

                                                Int64 idNhanVien = -1;
                                                string tenNhanVien = "";
                                                string diaChi = "";
                                                string masoNhanVien = "";
                                                string phongBan = "";
                                                string chucVu = "";
                                                string fileAnhKhuonMatChinh = "";
                                                string fileAnhTrungKhop = "";

                                                bool isSuKienLienKet = false;
                                                bool isNhanVienBiKhoa = false;
                                                bool isMoCua = false;
                                                string maKhongMoCua = "";
                                                bool isGiaMao = false;

                                                string namSinh = "";
                                                string bietDanh = "";
                                                string vuViec = "";
                                                string dienThoai = "";

                                                string tenNhom_NhanVien = "";
                                                string ghiChuSQL = "";

                                                if (objResponseAIFace[i].identificationResults.Count > 0)
                                                {
                                                    // Kết quả đối chiếu
                                                    IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                                                    Int64.TryParse(identificationResult.face_id, out idNhanVien);

                                                    if (idNhanVien > -1)
                                                    {
                                                        NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
                                                        // Trường hợp khuôn mặt có trong danh sách đối tượng
                                                        if (nhanVien != null)
                                                        {
                                                            isDoiChieuThanhCong = true;
                                                            diemDoiChieu = identificationResult.recognition_score;
                                                            scoreNhanDang = identificationResult.recognition_score;
                                                            fileAnhTrungKhop = identificationResult.reg_img_path;
                                                            tenNhom_NhanVien = nhanVien.Nhom;
                                                            isNhanVienBiKhoa = nhanVien.IsKhoaNhanVien;
                                                            tenNhanVien = nhanVien.HoTen;
                                                            diaChi = nhanVien.DiaChi;
                                                            masoNhanVien = nhanVien.MaSoNhanVien;
                                                            phongBan = nhanVien.PhongBan;
                                                            chucVu = nhanVien.ChucVu;
                                                            fileAnhKhuonMatChinh = nhanVien.FileAnhKhuonMatChinh;
                                                            namSinh = nhanVien.NamSinh;
                                                            bietDanh = nhanVien.BietDanh + "";
                                                            vuViec = nhanVien.VuViec + "";
                                                            dienThoai = nhanVien.DienThoai + "";
                                                            ghiChuSQL = nhanVien.GhiChu + "";
                                                        }
                                                        // Trường hợp khuôn mặt có trong danh sách đối tượng
                                                        else
                                                        {
                                                            idNhanVien = -1;
                                                            isDoiChieuThanhCong = false;
                                                        }
                                                    }
                                                }

                                                double diemSoHienThi = 0;
                                                if (scoreNhanDang > 0)
                                                {
                                                    diemSoHienThi = (double)((scoreNhanDang * 100 - MainForm.configs.ptdt_b) / MainForm.configs.ptdt_a);
                                                    if (diemSoHienThi > 99)
                                                        diemSoHienThi = 99;
                                                }

                                                int gateID = currentCamera.GateID;
                                                int cameraID = currentCamera.ID;
                                                string kinhDo = hieuUngAIs.kinhDo + "";
                                                string viDo = hieuUngAIs.viDo + "";
                                                //string ipMayXuLy = currentDiemGS.IPMayXuLy.ToString();
                                                string ipMayXuLy = MainForm.configs.ipMayTinh;

                                                #endregion

                                                #region Kết quả đối chiếu thành công => ghi hình hoặc mở cửa
                                                if (isDoiChieuThanhCong)
                                                {
                                                    isMoCua = true;
                                                    //ghi hình
                                                    Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, anhChupYeuCauNDKM.pathAnhChup + ".mp4"));

                                                    //kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                                                    if (hieuUngAIs.tenNhom != "" && hieuUngAIs.tenNhom != "TẤT CẢ")
                                                    {
                                                        if (tenNhom_NhanVien != hieuUngAIs.tenNhom)
                                                        {
                                                            isMoCua = false;
                                                            //maKhongMoCua = "Đối tượng không có trong nhóm cảnh báo của camera";
                                                            maKhongMoCua = "101";
                                                        }
                                                    }
                                                }

                                                if (isMoCua)
                                                {
                                                    //Task.Run(() => MoCua(index));
                                                }
                                                #endregion

                                                #region lưu vào CSDL SQLServer
                                                string tenBangEvent = "tblEvent_" + anhChupYeuCauNDKM.ngayGio.ToString("yyyy_MM");
                                                string commandString = "insert into " + tenBangEvent + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, FaceRecX, FaceRecY, FaceRecWidth, FaceRecHeight, GioiTinh, Tuoi, ListRec, IsDoiChieuThanhCong, IDNhanVien, TenNhanVien, DiaChi, MaSoNhanVien, PhongBan, ChucVu, FileAnhKhuonMatChinh, FileAnhTrungKhop, GhiChu, DiemDoiChieu, DiemDoiChieuHienThi, DiemDoiChieuGH, NguongChonTrackbarDoiChieu, ScoreNhoNhatSetting, ScoreLonNhatSetting, isSuKienLienKet, IsKhoaNhanVien, IsMoCua, MaKhongMoCua, ConfidenceDetect, ChiTietJson, TenCam, NamSinh, BietDanh, VuViec, DonViCanCanhBao, IsMatTrucDien, GateID, LaneLocation, CameraID, IPMayXuLy, KinhDo, ViDo) values ('"
                                                        + anhChupYeuCauNDKM.ngayGio + "', " + currentCamera.Chanel + ", N'" + anhChupYeuCauNDKM.pathAnhChup + "', N'" + fileAnhKM + "', " + x_ + ", " + y_ + ", " + w_ + ", " + h_ + ", '" + gioitinh + "', " + tuoi + ", N'" + listRecSQL + "', '" + isDoiChieuThanhCong + "', " + idNhanVien + ", N'" + tenNhanVien + "', N'" + diaChi + "', N'" + masoNhanVien + "', N'" + phongBan + "', N'" + chucVu + "', N'" + fileAnhKhuonMatChinh + "', N'" + fileAnhTrungKhop + "', N'" + ghiChuSQL + "', " + scoreNhanDang + ", " + diemSoHienThi + ", " + scorelimit + ", " + nguongChonTrackbarDoiChieu + ", " + MainForm.configs.nguongScoreThapNhat + ", " + MainForm.configs.nguongScoreCaoNhat + ", '" + isSuKienLienKet + "', '" + isNhanVienBiKhoa + "', '" + isMoCua + "', N'" + tenNhom_NhanVien + "', " + scoreDetectFace + ", N'" + ChiTietJsonLuuSQL + "', N'" + tencam + "', N'" + namSinh + "', N'" + bietDanh + "', N'" + vuViec + "', N'" + dienThoai + "', '" + isMatTrucDien + "', " + gateID + ", N'" + diaDiem + "', " + cameraID + ", '" + ipMayXuLy + "', '" + kinhDo + "', '" + viDo + "')";

                                                object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");
                                                if (ob != null)
                                                {
                                                    Int64 idEvent = Int64.Parse(ob.ToString());

                                                    #region kiểm tra xem có cần nhận dạng thêm cảm xúc, khẩu trang, kính, râu ria

                                                    int modeXuLy = -1;//0-ca hai, 1-emotion, 2-khautrang, kinh, rauria

                                                    if (MainForm.configs.isFaceEmotion && MainForm.configs.isFaceKhauTrangKinhRau)
                                                    {
                                                        modeXuLy = 0;
                                                    }
                                                    else if (MainForm.configs.isFaceEmotion)
                                                    {
                                                        modeXuLy = 1;
                                                    }
                                                    else if (MainForm.configs.isFaceKhauTrangKinhRau)
                                                    {
                                                        modeXuLy = 2;
                                                    }

                                                    
                                                    #endregion

                                                    #region Thêm khuôn mặt nhận dạng được vào List kết quả
                                                    KetQuaObjectAI kqKhuonMat = new KetQuaObjectAI();
                                                    kqKhuonMat.IndexCam = currentCamera.ID;
                                                    kqKhuonMat.TenCam = tenCameras;//MainForm.configs.cameras[kmtd.index-1].TextOverlay;// Trừ 1 vì bắt đầu từ cam[0] nhưng textOverlay bắt đầu từ Cam1
                                                    kqKhuonMat.MaSoDiemGS = ChanelIDCamView100;


                                                    kqKhuonMat.EventDateTime = anhChupYeuCauNDKM.ngayGio;
                                                    //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                                                    kqKhuonMat.IsDoiChieuOK = isDoiChieuThanhCong;
                                                    kqKhuonMat.IdEvent = idEvent;
                                                    kqKhuonMat.LoaiBaoCao = "khuon_mat";
                                                    kqKhuonMat.TenDoiTuong = tenNhanVien;

                                                    kqKhuonMat.PhongBan = phongBan;
                                                    kqKhuonMat.ChucVu = chucVu;

                                                    kqKhuonMat.NamSinh = namSinh;
                                                    kqKhuonMat.DiaChi = diaChi;
                                                    kqKhuonMat.Nhom = tenNhom_NhanVien;
                                                    kqKhuonMat.GhiChu = ghiChuSQL;

                                                    kqKhuonMat.FileAnhTrungKhop = fileAnhTrungKhop;
                                                    //if (MainForm.configs.ipMayTinh == Configuration.IPMayChu || Configuration.IPMayChu == "127.0.0.1")
                                                    //{
                                                    //    kqKhuonMat.FileAnhTrungKhop = fileAnhTrungKhop;
                                                    //}
                                                    //else
                                                    //{
                                                    //    kqKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(fileAnhTrungKhop, Configuration.IPMayChu);
                                                    //}
                                                    kqKhuonMat.FileAnh = fileAnhKM;

                                                    kqKhuonMat.PathImageAIObj = fileAnhKM;
                                                    if (MainForm.configs.isSendBuffer && File.Exists(fileAnhKM))
                                                    {
                                                        kqKhuonMat.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhKM);
                                                    }

                                                    kqKhuonMat.PathImageToanCanh = pathAnhGoc;
                                                    kqKhuonMat.PathImageToanCanhVeHinh = pathAnhVeHinh;
                                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                                                    kqKhuonMat.PathAIDacTinhKM = fileAnhKM.Replace("KM.jpg", "DacDiemAI");

                                                    kqKhuonMat.IdDoiTuong = idNhanVien;

                                                    kqKhuonMat.FaceRecX = x_;
                                                    kqKhuonMat.FaceRecY = y_;
                                                    kqKhuonMat.FaceRecWidth = w_;
                                                    kqKhuonMat.FaceRecHeight = h_;
                                                    kqKhuonMat.ListFaceRecs = listRecSQL;

                                                    kqKhuonMat.IsMoCua = isMoCua;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm

                                                    kqKhuonMat.DiemDoiChieuHienThi = diemSoHienThi;
                                                    kqKhuonMat.NguongChonTrackbarDoiChieu = nguongChonTrackbarDoiChieu;

                                                    kqKhuonMat.RecBienSo = new Rectangle(x_, y_, w_, h_);
                                                    
                                                    kqKhuonMat.KinhDo = kinhDo;
                                                    kqKhuonMat.ViDo = viDo;
                                                    kqKhuonMat.IpMayXuLy = MainForm.configs.ipMayTinh.ToString();

                                                    listKQKhuonMats.Add(kqKhuonMat);

                                                    if (modeXuLy >= 0)
                                                    {
                                                        Task.Run(() => NhanDangEmotionKT_Kinh(tenBangEvent, idEvent, modeXuLy, fileAnhKM, kqKhuonMat));
                                                    }
                                                    #endregion

                                                    if (allowSyncImageToServer)
                                                    {
                                                        //Đặc tính khuôn mặt
                                                        if (!string.IsNullOrEmpty(kqKhuonMat.PathAIDacTinhKM) && File.Exists(kqKhuonMat.PathAIDacTinhKM))
                                                            listFtpFiles.Add(kqKhuonMat.PathAIDacTinhKM);
                                                        //Ảnh cắt khuôn mặt
                                                        if (!string.IsNullOrEmpty(kqKhuonMat.PathImageAIObj) && File.Exists(kqKhuonMat.PathImageAIObj))
                                                            listFtpFiles.Add(kqKhuonMat.PathImageAIObj);
                                                    }
                                                }
                                                #endregion
                                            }
                                            #endregion

                                            /**/
                                            LuuAnhTCVeHinhKM(pathAnhGoc, pathAnhVeHinh, listKQKhuonMats);
                                            //Configuration.logger.Information(listKQKhuonMats.Count.ToString());
                                        }

                                        #region Đẩy vào hàng chờ ftp
                                        if (allowSyncImageToServer)
                                        {
                                            if (!string.IsNullOrEmpty(pathAnhGoc) && File.Exists(pathAnhGoc))
                                                listFtpFiles.Add(pathAnhGoc);

                                            if (!string.IsNullOrEmpty(pathAnhVeHinh) && File.Exists(pathAnhVeHinh))
                                                listFtpFiles.Add(pathAnhVeHinh);

                                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                                        }
                                        #endregion
                                    }
                                }
                            }
                            #endregion
#region Nếu list kết quả khuôn mặt có giá trị thì tạo Event để đẩy ra MainForm
                            if (listKQKhuonMats.Count > 0 && NhanDangKMCompleteEvent != null)
                            {
                                //NhanDangKhuonMatComplete2(listKQKhuonMats);
                                NhanDangKMCompleteEvent(this, listKQKhuonMats);
                            }
                            #endregion

                            //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " end NDKM, " + anhChupYeuCauNDKM.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                        }

                        Interlocked.Decrement(ref numOfFaceTask);
                    }
                };
                Task task = new Task(myaction);
                task.Start();

                await task;

                //// Làm gì đó sau khi chạy Task ở đây
                //Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

                // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
            }
            catch (Exception ex)
            {
                Console.WriteLine("NDKM: " + ex.ToString());
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", NDKM error: " + ex.ToString());
            }
        }

        private void LuuAnhTCVeHinhKM(string pathAnhGoc, string pathAnhVeHinh, List<KetQuaObjectAI> listKQKhuonMats)
        {
            try
            {
                if (!File.Exists(pathAnhVeHinh))
                {
                    Font arialFont = new Font("Arial", 20);
                    Pen penRed = new Pen(Color.Red, 2);
                    Pen penYellow = new Pen(Color.Yellow, 2);

                    using (FileStream fs = new FileStream(pathAnhGoc, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Bitmap bmp = new Bitmap(fs)) // tạo trực tiếp từ FS
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        // Vẽ các rec và text
                        foreach (var item in listKQKhuonMats)
                        {
                            Rectangle rec = new Rectangle(
                                item.RecBienSo.X,
                                item.RecBienSo.Y,
                                item.RecBienSo.Width,
                                item.RecBienSo.Height
                            );
                            g.DrawRectangle(penYellow, rec);
                            if (!string.IsNullOrEmpty(item.TenDoiTuong))
                            {
                                g.DrawString(item.TenDoiTuong, arialFont, Brushes.Yellow, rec.X, rec.Y - 30);
                            }
                        }

                        // Lưu ra file
                        bmp.Save(pathAnhVeHinh, ImageFormat.Jpeg);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("LuuAnhTCVeHinhKM: " + ex);
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", VeKhuonMatLenAnh " + ex);
            }
        }


        private void NhanDangEmotionKT_Kinh(string tenBang, Int64 idEvent, int modeXuLy, string fileAnhKM, KetQuaObjectAI kqKhuonMat)
        {
            try
            {
                string CamXuc = "";
                string KhauTrang = "";
                string DeoKinh = "";
                string RauRia = "";
                
                if (File.Exists(fileAnhKM))
                {
                    string diaChiAPI = "http://" + MainForm.configs.apiFaceEmotionIP + ":" + MainForm.configs.apiFaceEmotionPort.ToString();
                    var client = new RestSharp.RestClient(diaChiAPI);
                    client.Timeout = 5000;

                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/FaceEmotionAI" + apiIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };

                    ThongTinRequestFaceEmotion ttRequet = new ThongTinRequestFaceEmotion();
                    ttRequet.fileanh = fileAnhKM;
                    ttRequet.modexuly = modeXuLy;
                    request.AddJsonBody(ttRequet);

                    var responseEmotion = client.Execute(request);

                    if (responseEmotion.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (responseEmotion.Content != "" && responseEmotion.Content.Length > 3)
                        {
                            TraLoiFull_AI_FaceEmotion traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_FaceEmotion>(responseEmotion.Content);
                            List<FaceEmotionAI> listEmotions = traLoiFull_AI.listEmotions;
                            List<FaceEmotionAI> listKinhs = traLoiFull_AI.listKinhs;
                            if (listEmotions.Count > 0)
                            {
                                CamXuc = listEmotions[0].tennhan;
                            }
                            bool coKhauTrang = false;
                            bool coKinhRam = false;
                            if (listKinhs.Count > 0)
                            {
                                for (int i = 0; i < listKinhs.Count; i++)
                                {
                                    if (listKinhs[i].tennhan == "khau_trang")
                                    {
                                        KhauTrang = listKinhs[i].tennhan;
                                        coKhauTrang = true;
                                    }    
                                    else if (listKinhs[i].tennhan == "rau")
                                        RauRia = listKinhs[i].tennhan;
                                    else if (listKinhs[i].tennhan == "kinh")
                                    {
                                        DeoKinh = listKinhs[i].tennhan;
                                    }
                                    else if (listKinhs[i].tennhan == "kinh_ram")
                                    {
                                        coKinhRam = true;
                                        DeoKinh = listKinhs[i].tennhan;
                                    }
                                }
                            }

                            if (coKhauTrang && coKinhRam && DateTime.UtcNow.Subtract(lastTimeCanhBaoKhauTrangKinhRam).TotalSeconds >= 5)
                            {
                                if (kqKhuonMat != null && NhanDangKhauTrangKinhCompleteEvent != null)
                                {
                                    kqKhuonMat.LoaiBaoCao = "khautrang_kinhram";
                                    //NhanDangKhuonMatComplete2(listKQKhuonMats);
                                    NhanDangKhauTrangKinhCompleteEvent(this, kqKhuonMat);
                                    lastTimeCanhBaoKhauTrangKinhRam = DateTime.UtcNow;
                                }
                            }
                        }
                    }

                }

                string ketqua = CamXuc + KhauTrang + DeoKinh + RauRia;
                if (ketqua != "")
                {
                    string commandUpdate = "update " + tenBang + " set CamXuc = '" + CamXuc + "', KhauTrang = '" + KhauTrang + "', DeoKinh = '" + DeoKinh + "', RauRia = '" + RauRia + "' where ID = " + idEvent;
                    MainForm.configs.ExecuteCommand(commandUpdate);
                    LogInfo_Debug(commandUpdate);
                }
            }
            catch (Exception ex)
            {
                LogError("CAM :" + currentCamera.ID + "-" + currentCamera.Name + ", NhanDangEmotionKT_Kinh error: " + ex.ToString());
            }
        }
        #endregion

        #region Task nhan dang AI nguoi
        private int numOfHeadTask = 0;
        private void NhanDangAINguoi(bool isCoChupAnhVungCam, bool isCoChupAnhDD, bool isCoChupAnhRoiDi, string anhChupYeuCauNDNguoi, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                Interlocked.Increment(ref numOfHeadTask);

                LogInfo_Debug("CAM " + currentCamera.ID + "-" + currentCamera.Name + " start NDNGUOI, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                string uri = "/NhanDangHeadNguoiColorAI" + apiIndex.ToString();
                if (MainForm.configs.modelAINguoi == 1)
                {
                    uri = "/NhanDangNguoiXeAI";
                }

                #region send request to AI SERVER
                string diaChiAPI = "http://" + MainForm.configs.apiHeadIP + ":" + MainForm.configs.apiHeadPort.ToString();
                var client = new RestSharp.RestClient(diaChiAPI);
                client.Timeout = 5000;

                var request = new RestSharp.RestRequest
                {
                    Resource = uri,
                    Method = RestSharp.Method.POST
                };

                if (MainForm.configs.modelAINguoi == 0)
                {
                    ThongTinRequestVuKhiChay ttRequet = new ThongTinRequestVuKhiChay();
                    //if (configs.isSuDungAnhBitmap)
                    //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                    //else
                    //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                    ttRequet.fileanh = anhChupYeuCauNDNguoi;

                    ttRequet.rec_gh_x = recGioiHan.X;
                    ttRequet.rec_gh_y = recGioiHan.Y;
                    ttRequet.rec_gh_w = recGioiHan.Width;
                    ttRequet.rec_gh_h = recGioiHan.Height;
                    ttRequet.plate_w_min = currentCamera.MinPlateWidth;
                    ttRequet.plate_w_max = currentCamera.MaxPlateWidth;
                    ttRequet.plate_h_min = currentCamera.MinPlateHeight;
                    ttRequet.plate_h_max = currentCamera.MaxPlateHeight;
                    //modexuly : 0-head + nguoi, 1-Head only, 2-Nguoi only, 3-ColorAI only
                    ttRequet.modexuly = 2; /*Sử dụng mô hình người của YOLO để nhận dạng*/
                    ttRequet.key = MainForm.configs.apiHeadKey;

                    request.AddJsonBody(ttRequet);
                }
                else
                {
                    NguoiXeRequest ttRequet = new NguoiXeRequest();
                    //if (configs.isSuDungAnhBitmap)
                    //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                    //else
                    //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                    ttRequet.fileanh = anhChupYeuCauNDNguoi;

                    ttRequet.rec_gh_x = recGioiHan.X;
                    ttRequet.rec_gh_y = recGioiHan.Y;
                    ttRequet.rec_gh_w = recGioiHan.Width;
                    ttRequet.rec_gh_h = recGioiHan.Height;
                    ttRequet.object_w_min_nguoi = hieuUngAIs.minNguoiRong;
                    ttRequet.object_w_max_nguoi = hieuUngAIs.maxNguoiRong;
                    ttRequet.object_h_min_nguoi = 0;//hieuUngAIs.minNguoiCao;
                    ttRequet.object_h_max_nguoi = 0;//hieuUngAIs.maxNguoiCao;


                    ttRequet.mode_nhan_dang = 1; /*Sử dụng mô hình người của YOLO để nhận dạng*/
                    ttRequet.key = MainForm.configs.apiHeadKey;

                    request.AddJsonBody(ttRequet);
                }
                var response = client.Execute(request);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        if (MainForm.configs.modelAINguoi == 0)
                        {
                            TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_HeadNguoiColor>(retStr);
                            List<VuKhiChayAI> listNguois = traLoiFull_AI_AnNinh.listNguois;

                            if (isCoChupAnhDD)
                            {
                                if (listNguois != null && listNguois.Count > hieuUngAIs.soNguoiDamDong)
                                {
                                    listFileCoDuLieu_DamDongs.TryAdd(anhChupYeuCauNDNguoi, anhChupYeuCauNDNguoi);

                                    Task.Run(() => XuLyDamDong(anhChupYeuCauNDNguoi, listNguois, recGioiHan, ngayGio));
                                }
                            }
                            if (isCoChupAnhVungCam)
                            {
                                if (listNguois != null && listNguois.Count > 0)
                                {
                                    Task.Run(() => XuLyVungCam(anhChupYeuCauNDNguoi, listNguois, traLoiFull_AI_AnNinh, recGioiHan, ngayGio));
                                }
                            }

                            if (isCoChupAnhRoiDi)
                            {
                                Task.Run(() => XuLyRoiDi(anhChupYeuCauNDNguoi, listNguois, traLoiFull_AI_AnNinh, recGioiHan, ngayGio));
                            }
                        }
                        else
                        {
                            NguoiXeAnswer traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<NguoiXeAnswer>(retStr);
                            List<VuKhiChayAI> listNguois = traLoiFull_AI_AnNinh.ketquaNDNguoiXe;

                            if (isCoChupAnhDD)
                            {
                                if (listNguois != null && listNguois.Count > hieuUngAIs.soNguoiDamDong)
                                {
                                    listFileCoDuLieu_DamDongs.TryAdd(anhChupYeuCauNDNguoi, anhChupYeuCauNDNguoi);

                                    Task.Run(() => XuLyDamDong(anhChupYeuCauNDNguoi, listNguois, recGioiHan, ngayGio));
                                }
                            }
                            if (isCoChupAnhVungCam)
                            {
                                if (listNguois != null && listNguois.Count > 0)
                                {
                                    Task.Run(() => XuLyVungCam(anhChupYeuCauNDNguoi, listNguois, recGioiHan, ngayGio));
                                }

                            }
                            if (isCoChupAnhRoiDi)
                            {
                                if (listNguois != null && listNguois.Count > 0)
                                    Task.Run(() => XuLyRoiDi(anhChupYeuCauNDNguoi, listNguois, traLoiFull_AI_AnNinh, recGioiHan, ngayGio));
                            }
                        }
                    }
                }

                LogInfo_Debug("CAM " + currentCamera.ID + "-" + currentCamera.Name + " end NDNGUOI, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangAINguoi error: " + ex.ToString());
            }
            finally
            {
                Interlocked.Decrement(ref numOfHeadTask);
            }
        }
        #endregion

        #region Task xuly dam dong

        DateTime listLanCuoiDamDongs = DateTime.Now.AddMinutes(-10);

        private void XuLyDamDong(string fileAnhGoc, List<VuKhiChayAI> listObjectNguois, Rectangle recVungGiamSat, DateTime eventDateTime)
        {
            try
            {
                //MainForm.configs.SetControlPropertyValue(label4, "Text", " " + DateTime.Now.ToString());

                int soNguoiGioiHan = hieuUngAIs.soNguoiDamDong;

                List<Rectangle> listRecNguois = new List<Rectangle>();
                for (int i = 0; i < listObjectNguois.Count; i++)
                {
                    // Mở rộng kích thước so với thực tế người detect
                    int rec_x = listObjectNguois[i].rec_x - listObjectNguois[i].rec_w / 3;
                    if (rec_x < 0)
                    {
                        rec_x = 0;
                    }
                    int rec_y = listObjectNguois[i].rec_y - listObjectNguois[i].rec_h / 5;
                    if (rec_y < 0)
                    {
                        rec_y = 0;
                    }
                    int rec_w = listObjectNguois[i].rec_w + listObjectNguois[i].rec_w * 2 / 3;
                    int rec_h = listObjectNguois[i].rec_h + listObjectNguois[i].rec_h * 2 / 5;

                    Rectangle rec = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                    listRecNguois.Add(rec);
                }

                //DrawBorder2Image(index, listObjectNguois, new Bitmap(bmp), ref isCoCanhBao, fileAnhDamDong, recVungCam, soNguoiGioiHan, ref soNguoiThucTe, hieuUngAIs.minNguoiRong, hieuUngAIs.maxNguoiRong, listRecNguois);

                List<Rectangle> listNguoiGiaoNhaus1 = new List<Rectangle>();
                KiemTraGiaoNhau(ref listNguoiGiaoNhaus1, ref listRecNguois, 0);

                List<Rectangle> listNguoiGiaoNhaus2 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus2, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus3 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus3, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus4 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus4, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus5 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus5, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus6 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus6, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus7 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus7, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus8 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus8, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus9 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus9, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus10 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus10, ref listRecNguois, 0);
                }

                List<Rectangle> listRecCanhBaos = new List<Rectangle>();
                if (listNguoiGiaoNhaus1.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus1);
                if (listNguoiGiaoNhaus2.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus2);
                if (listNguoiGiaoNhaus3.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus3);
                if (listNguoiGiaoNhaus4.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus4);
                if (listNguoiGiaoNhaus5.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus5);
                if (listNguoiGiaoNhaus6.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus6);
                if (listNguoiGiaoNhaus7.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus7);
                if (listNguoiGiaoNhaus8.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus8);
                if (listNguoiGiaoNhaus9.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus9);
                if (listNguoiGiaoNhaus10.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus10);

                if (listRecCanhBaos.Count > 0)
                {
                    string fileAnhViPham = fileAnhGoc + "VHDD.jpg";
                    VeHinh(new Bitmap(fileAnhGoc), fileAnhViPham + ".jpg", recVungGiamSat, listRecCanhBaos.ToArray());

                    List<List<IntPoint>> solutionUnion = new List<List<IntPoint>>();
                    layListUnion(ref solutionUnion, listRecCanhBaos);
                    List<Point> points = new List<Point>();
                    for (int i = 0; i < solutionUnion[0].Count; i++)
                    {
                        points.Add(new Point((int)solutionUnion[0][i].X, (int)solutionUnion[0][i].Y));
                    }
                    VeHinh2(new Bitmap(fileAnhGoc), fileAnhViPham, recVungGiamSat, points.ToArray());

                    bool XacNhanXoa = false;
                    string LyDoXoaTam = "";
                    if (listLanCuoiDamDongs.AddSeconds(hieuUngAIs.tgKhoaGiua2CBDamDongLienTiep) <= eventDateTime)
                    {
                        XacNhanXoa = false;
                        listLanCuoiDamDongs = eventDateTime;
                    }
                    else
                    {
                        XacNhanXoa = true;
                        LyDoXoaTam = "Canh bao duoi 60 giay";
                    }


                    ViPhamAnNinh viPham = new ViPhamAnNinh();
                    viPham.EventDateTime = eventDateTime;
                    viPham.indexCamera = currentCamera.ID;
                    viPham.FileAnhGoc = fileAnhGoc;
                    viPham.FileAnh = fileAnhViPham;
                    viPham.RecognizeTime = 0;
                    viPham.XacNhanXoa = XacNhanXoa;
                    viPham.ThumbnailTime = "";
                    viPham.LyDoXoaTam = LyDoXoaTam;
                    viPham.ToaDoCanhBao = "";
                    viPham.NoiDungCanhBao = "";
                    viPham.MaSoDiemGS = ChanelIDCamView100;
                    viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                    viPham.Confidence = 0;
                    viPham.NoiDungCanhBao = "DamDong";
                    viPham.TraLoiFullAI = JsonConvert.SerializeObject(listObjectNguois, Formatting.Indented);
                    viPham.VungGioiHanGiamSat = recVungGiamSat.X + ";" + recVungGiamSat.Y + ";" + recVungGiamSat.Width + ";" + recVungGiamSat.Height;
                    viPham.SoNguoi = listObjectNguois.Count.ToString() + "/" + hieuUngAIs.soNguoiDamDong;
                    //viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                    //lưu SQL
                    string tenBang = "tblEventDamDong_" + viPham.EventDateTime.ToString("yyyy_MM");
                    string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, SoNguoi, ViTri, IPMayXuLy, KinhDo, ViDo) values ('" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + ChanelIDCamView100 + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', '" + viPham.SoNguoi + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";
                    object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                    Int64 idEvent = 0;
                    if (ob != null && !XacNhanXoa)
                    {
                        idEvent = Int64.Parse(ob.ToString());

                        //luu thong tin vao bang temp
                        string commandTemp = "insert into tblEventTempDamDong (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, SoNguoi, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + ChanelIDCamView100 + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', '" + viPham.SoNguoi + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";

                        MainForm.configs.ExecuteCommand(commandTemp);

                        //ghi hình
                        Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, viPham.FileAnh + ".mp4"));

                        if (idEvent > 0)
                        {
                            KetQuaObjectAI kqDamDong = new KetQuaObjectAI();
                            kqDamDong.IndexCam = currentCamera.ID;
                            kqDamDong.TenCam = tenCameras;//currentCamera.TextOverlay;
                            kqDamDong.MaSoDiemGS = ChanelIDCamView100;
                            kqDamDong.KinhDo = hieuUngAIs.kinhDo;
                            kqDamDong.ViDo = hieuUngAIs.viDo;
                            kqDamDong.IpMayXuLy = MainForm.configs.ipMayTinh;
                            kqDamDong.EventDateTime = eventDateTime;
                            //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                            kqDamDong.IsDoiChieuOK = false;
                            //kqKhuonMat.recCanhBao = recCanhBao;
                            //kqKhuonMat.IDEvent = idEvent;
                            kqDamDong.LoaiBaoCao = "dam_dong";
                            kqDamDong.TenDoiTuong = "";
                            kqDamDong.FileAnhTrungKhop = "";
                            kqDamDong.FileAnh = fileAnhViPham;
                            if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                            {
                                kqDamDong.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");

                            }
                            kqDamDong.PathImageAIObj = fileAnhViPham + ".jpg";
                            kqDamDong.PathImageToanCanh = fileAnhGoc;
                            kqDamDong.PathImageToanCanhVeHinh = fileAnhViPham;
                            kqDamDong.LoiViPham = "DamDong";
                            kqDamDong.IdEvent = idEvent;

                            if (NhanDangDamDongCompleteEvent != null)
                            {
                                NhanDangDamDongCompleteEvent(this, kqDamDong);
                            }

                            #region đẩy dữ liệu về máy chủ FTP
                            if (allowSyncImageToServer)
                            {
                                List<string> listFtpFiles = new List<string>();
                                if (!string.IsNullOrEmpty(kqDamDong.PathImageAIObj) && File.Exists(kqDamDong.PathImageAIObj))
                                    listFtpFiles.Add(kqDamDong.PathImageAIObj);
                                if (!string.IsNullOrEmpty(kqDamDong.PathImageToanCanh) && File.Exists(kqDamDong.PathImageToanCanh))
                                    listFtpFiles.Add(kqDamDong.PathImageToanCanh);
                                if (!string.IsNullOrEmpty(kqDamDong.PathImageToanCanhVeHinh) && File.Exists(kqDamDong.PathImageToanCanhVeHinh))
                                    listFtpFiles.Add(kqDamDong.PathImageToanCanhVeHinh);

                                listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                            }
                            #endregion

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyDamDong error: " + ex.ToString());
            }
        }
        private void KiemTraGiaoNhau(ref List<Rectangle> listID_RecNguoiCanhBao1, ref List<Rectangle> listRecNguois1, int index)
        {
            try
            {
                #region kiem tra giao nhau 1
                Rectangle rec1 = listRecNguois1[index];
                listID_RecNguoiCanhBao1.Add(rec1);

                List<IntPoint> listPoint = new List<IntPoint>();
                listPoint.Add(new IntPoint(rec1.X, rec1.Y));
                listPoint.Add(new IntPoint(rec1.X + rec1.Width, rec1.Y));
                listPoint.Add(new IntPoint(rec1.X + rec1.Width, rec1.Y + rec1.Height));
                listPoint.Add(new IntPoint(rec1.X, rec1.Y + rec1.Height));

                listRecNguois1.RemoveAt(0);
                bool isCoBreak = false;

                xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);

                if (isCoBreak)
                {
                    xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                    if (isCoBreak)
                    {
                        xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                        if (isCoBreak)
                        {
                            xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                            if (isCoBreak)
                            {
                                xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                if (isCoBreak)
                                {
                                    xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                    if (isCoBreak)
                                    {
                                        xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                        if (isCoBreak)
                                        {
                                            xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                            if (isCoBreak)
                                            {
                                                xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                                if (isCoBreak)
                                                {
                                                    xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", KiemTraGiaoNhau error: " + ex.ToString());
            }
        }
        
        private void xuLyGiaoNhau(ref List<IntPoint> listPoint, ref List<Rectangle> listRecNguois, ref bool isCoBreak, ref List<Rectangle> listID_RecNguoiCanhBao)
        {
            try
            {
                if (listRecNguois.Count > 0)
                {
                    for (int i = 0; i < listRecNguois.Count; i++)
                    {
                        List<List<IntPoint>> solutionUnion = new List<List<IntPoint>>();
                        bool isCoGiaoNhau = false;
                        check2Polygon(listPoint, listRecNguois[i], ref solutionUnion, ref isCoGiaoNhau);
                        if (isCoGiaoNhau)
                        {
                            listID_RecNguoiCanhBao.Add(listRecNguois[i]);
                            listRecNguois.RemoveAt(i);
                            listPoint = solutionUnion[0];
                            isCoBreak = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", xuLyGiaoNhau error: " + ex.ToString());
            }
        }
        
        public void check2Polygon(List<IntPoint> listPoint, Rectangle rec, ref List<List<IntPoint>> solutionUnion, ref bool isCoGiaoNhau)
        {
            try
            {
                //List<IntPoint> Path = new List<IntPoint>();
                List<List<IntPoint>> subj = new List<List<IntPoint>>(1);
                subj.Add(new List<IntPoint>(listPoint.Count));
                for (int i = 0; i < listPoint.Count; i++)
                {
                    //subj[0].Add(new IntPoint(listPoint[i].X, listPoint[i].Y));
                    subj[0].Add(listPoint[i]);
                }
                //subj[0].Add(new IntPoint(180, 200));
                //subj[0].Add(new IntPoint(260, 200));
                //subj[0].Add(new IntPoint(260, 150));
                //subj[0].Add(new IntPoint(180, 150));

                List<List<IntPoint>> clip = new List<List<IntPoint>>(1);
                clip.Add(new List<IntPoint>(4));
                clip[0].Add(new IntPoint(rec.X, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y + rec.Height));
                clip[0].Add(new IntPoint(rec.X, rec.Y + rec.Height));
                //clip[0].Add(new IntPoint(190, 210));
                //clip[0].Add(new IntPoint(240, 210));
                //clip[0].Add(new IntPoint(240, 130));
                //clip[0].Add(new IntPoint(190, 130));

                //DrawPolygons(subj, Color.FromArgb(0x16, 0, 0, 0xFF),
                //  Color.FromArgb(0x60, 0, 0, 0xFF));
                //DrawPolygons(clip, Color.FromArgb(0x20, 0xFF, 0xFF, 0),
                //  Color.FromArgb(0x30, 0xFF, 0, 0));

                List<List<IntPoint>> solution = new List<List<IntPoint>>();

                Clipper c = new Clipper();
                c.AddPaths(subj, PolyType.ptSubject, true);
                c.AddPaths(clip, PolyType.ptClip, true);
                c.Execute(ClipType.ctIntersection, solution, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
                //c.Execute(ClipType.ctIntersection, solution, PolyFillType.pftEvenOdd, PolyFillType.pftEvenOdd);
                if (solution.Count != 0)
                {
                    isCoGiaoNhau = true;
                    Clipper c2 = new Clipper();
                    c2.AddPaths(subj, PolyType.ptSubject, true);
                    c2.AddPaths(clip, PolyType.ptClip, true);
                    c2.Execute(ClipType.ctUnion, solutionUnion, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", check2Polygon error: " + ex.ToString());
            }

        }

        public void layListUnion(ref List<List<IntPoint>> solutionUnion, List<Rectangle> rectangles)
        {
            try
            {
                //List<IntPoint> Path = new List<IntPoint>();
                List<List<IntPoint>> subj = new List<List<IntPoint>>(1);
                subj.Add(new List<IntPoint>(4));
                //for (int i = 0; i < 4; i++)
                //{
                //    subj[0].Add(new IntPoint(rectangles[0].X, rectangles[0].Y));

                //}
                subj[0].Add(new IntPoint(rectangles[0].X, rectangles[0].Y));
                subj[0].Add(new IntPoint(rectangles[0].X + rectangles[0].Width, rectangles[0].Y));
                subj[0].Add(new IntPoint(rectangles[0].X + rectangles[0].Width, rectangles[0].Y + rectangles[0].Height));
                subj[0].Add(new IntPoint(rectangles[0].X, rectangles[0].Y + rectangles[0].Height));

                List<List<IntPoint>> clip = new List<List<IntPoint>>(rectangles.Count - 1);
                for (int i = 1; i < rectangles.Count; i++)
                {
                    Rectangle rec = rectangles[i];
                    clip.Add(new List<IntPoint>(4));
                    clip[i - 1].Add(new IntPoint(rec.X, rec.Y));
                    clip[i - 1].Add(new IntPoint(rec.X + rec.Width, rec.Y));
                    clip[i - 1].Add(new IntPoint(rec.X + rec.Width, rec.Y + rec.Height));
                    clip[i - 1].Add(new IntPoint(rec.X, rec.Y + rec.Height));
                }

                //clip[0].Add(new IntPoint(190, 210));
                //clip[0].Add(new IntPoint(240, 210));
                //clip[0].Add(new IntPoint(240, 130));
                //clip[0].Add(new IntPoint(190, 130));

                //DrawPolygons(subj, Color.FromArgb(0x16, 0, 0, 0xFF),
                //  Color.FromArgb(0x60, 0, 0, 0xFF));
                //DrawPolygons(clip, Color.FromArgb(0x20, 0xFF, 0xFF, 0),
                //  Color.FromArgb(0x30, 0xFF, 0, 0));

                Clipper c2 = new Clipper();
                c2.AddPaths(subj, PolyType.ptSubject, true);
                c2.AddPaths(clip, PolyType.ptClip, true);
                c2.Execute(ClipType.ctUnion, solutionUnion, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", layListUnion error: " + ex.ToString());
            }

        }

        private void VeHinh(Bitmap image, string fileAnh, Rectangle recVungCam, Rectangle[] listRecs)
        {
            try
            {
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                using (var canvas = Graphics.FromImage(image))
                {
                    //vẽ vùng cấm
                    canvas.DrawRectangle(penRed, recVungCam);
                    canvas.DrawRectangles(penYellow, listRecs);
                    canvas.Flush();
                }

                MainForm.configs.SaveImage(image, fileAnh);
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", VeHinh error: " + ex.ToString());
            }
        }
       
        private void VeHinh2(Bitmap image, string fileAnh, Rectangle recVungCam, Point[] listPoints)
        {
            try
            {
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                using (var canvas = Graphics.FromImage(image))
                {

                    //vẽ vùng cấm
                    canvas.DrawRectangle(penRed, recVungCam);
                    canvas.DrawPolygon(penYellow, listPoints);
                    canvas.Flush();
                }

                MainForm.configs.SaveImage(image, fileAnh);

            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", VeHinh2 error: " + ex.ToString());
            }
        }

        #endregion

        #region Task xuly vung cam
        private void XuLyVungCam(string fileAnh, List<VuKhiChayAI> listNguois, TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh, Rectangle recGioiHan, DateTime ngayGio)
        {
            try
            {
                if (listNguois != null && listNguois.Count > 0)
                {
                    //xoa file trong danh sach cach day 60 giay
                    if (listDSCanhBaoVungCams.Count > 0)
                    {
                        List<int> listIndexDeletes = new List<int>();
                        for (int i = 0; i < listDSCanhBaoVungCams.Count; i++)
                        {
                            DSRecAnNinh dsRecAnNinh = listDSCanhBaoVungCams[i];
                            if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBVungCamLienTiep) <= DateTime.Now)
                            {
                                listIndexDeletes.Add(i);
                            }
                        }
                        if (listIndexDeletes.Count > 0)
                        {
                            listIndexDeletes.Sort();
                            for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                            {
                                listDSCanhBaoVungCams.RemoveAt(listIndexDeletes[i]);
                            }
                        }
                    }

                    listFileCoDuLieu_VungCams.TryAdd(fileAnh, fileAnh);

                    int countViPham = 0;
                    for (int i = 0; i < listNguois.Count; i++)
                    {
                        Rectangle recNguoi = new Rectangle(listNguois[i].rec_x, listNguois[i].rec_y, listNguois[i].rec_w, listNguois[i].rec_h);
                        int rec_x_crop = listNguois[i].rec_x + listNguois[i].rec_w * 1 / 5;
                        int rec_y_crop = listNguois[i].rec_y + listNguois[i].rec_h * 1 / 5;
                        int rec_w_crop = listNguois[i].rec_w - listNguois[i].rec_w * 2 / 5;
                        int rec_h_crop = listNguois[i].rec_h - listNguois[i].rec_h * 2 / 5;

                        Rectangle recNguoi_crop = new Rectangle(rec_x_crop, rec_y_crop, rec_w_crop, rec_h_crop);
                        bool isLuuTam = true;

                        if (check2Polygon(hieuUngAIs.polyVungCam, recNguoi_crop))
                        {
                            countViPham++;
                            string fileAnhViPham = fileAnh + "VHVC" + countViPham.ToString() + ".jpg";
                            if (hieuUngAIs.thuatToanVungCam == 0)//nguoi giao voi polyVungCam
                            {
                                isLuuTam = false;
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 100)//su dung pose (khung xuong)
                            {
                                //Bitmap bmp = new Bitmap(Image.FromFile(fileAnh));
                                //Bitmap bmp_crop = configs.CropImage(bmp, recNguoi);
                                //if (bmp_crop != null)
                                //{
                                //    string bmp_crop_string = Convert.ToBase64String(ByteUntils.GetByteArray(bmp_crop));
                                //    string diaChiAPI_BS = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();
                                //    var client_BS = new RestSharp.RestClient(diaChiAPI_BS);

                                //    client_BS.Timeout = 60000;
                                //    var request_BS = new RestSharp.RestRequest
                                //    {
                                //        Resource = "/NhanDangPoseAI" + index.ToString(),
                                //        Method = RestSharp.Method.POST
                                //    };
                                //    ThongTinRequestPose ttRequet_BS = new ThongTinRequestPose();
                                //    ttRequet_BS.fileanh = bmp_crop_string;
                                //    ttRequet_BS.fileanhluu = fileAnhViPham + ".jpg";
                                //    ttRequet_BS.modexuly = 0;
                                //    ttRequet_BS.key = configs.apiPoseKey;

                                //    request_BS.AddJsonBody(ttRequet_BS);

                                //    var responseGiaoThong = client_BS.Execute(request_BS);

                                //    if (responseGiaoThong.StatusCode == System.Net.HttpStatusCode.OK)
                                //    {
                                //        string retStr_BS = responseGiaoThong.Content;

                                //        if (!string.IsNullOrEmpty(retStr_BS) && retStr_BS.Length > 3)
                                //        {
                                //            TraLoiFull_AI_Pose traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose>(retStr_BS);
                                //            List<PoseAI> listBSTraloi = traLoiFull_AI.listPoses;
                                //            for (int j = 0; j < listBSTraloi.Count; j++)
                                //            {
                                //                PoseAI poseAI = listBSTraloi[j];
                                //                //poseAI.left_ankle_x, poseAI.left_ankle_y)
                                //                //int deltaX = Math.Abs(poseAI.left_ankle_x - poseAI.right_ankle_x);
                                //                //int deltaY = Math.Abs(poseAI.left_ankle_y - poseAI.right_ankle_y);
                                //                //Rectangle rec_ankle = configs.GetRectangle(new Point(poseAI.left_ankle_x, poseAI.left_ankle_y), new Point(poseAI.right_ankle_x, poseAI.right_ankle_y));
                                //                //int x_ = (int)(rec_ankle.X - deltaX / 5);
                                //                //if (x_ < 0)
                                //                //    x_ = 0;
                                //                //int y_ = (int)(rec_ankle.Y - deltaY / 5);
                                //                //if (y_ < 0)
                                //                //    y_ = 0;

                                //                //Rectangle rec_ankle_check = new Rectangle(x_, y_, (int)(rec_ankle.Width + 2 * deltaX / 5), (int)(rec_ankle.Height + 2 * deltaY / 5));

                                //                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new Point(poseAI.left_ankle_x, poseAI.left_ankle_y)) || IsPointInPolygon4(hieuUngAIs.polyVungCam, new Point(poseAI.right_ankle_x, poseAI.right_ankle_y)))
                                //                {
                                //                    isLuuTam = false;
                                //                    break;
                                //                }
                                //            }
                                //        }

                                //    }

                                //}
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 1 || hieuUngAIs.thuatToanVungCam == 2)//vùng chân (bottom rec bao quanh giao với vùng cấm)
                            {
                                //rectange bottom giao với poligon vùng cấm
                                //int rec_x_kt = recNguoi.X + (int)(0.25 * recNguoi.Width);
                                //int rec_y_kt = recNguoi.Y + recNguoi.Height - 10;
                                //int rec_w_kt = (int)(0.5*recNguoi.Width);
                                //int rec_h_kt = 10;
                                //Rectangle recNguoi_kt = new Rectangle(rec_x_kt, rec_y_kt, rec_w_kt, rec_h_kt);
                                //if (check2Polygon(hieuUngAIs.polyVungCam, recNguoi_kt))
                                //    isLuuTam = false;

                                //2 điểm đáy của recNguoi nằm trong poligon vùng cấm
                                int x_left = recNguoi.X;
                                int x_right = recNguoi.X + recNguoi.Width;

                                int y_bottom = recNguoi.Y + recNguoi.Height;
                                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new PointF(x_left, y_bottom), new PointF(x_right, y_bottom)))
                                    isLuuTam = false;
                            }

                            //Rectangle recKhoiChay = new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h);
                            //luu tam vao du lieu
                            XuLyVungCam2(fileAnhViPham, ngayGio, recNguoi, recGioiHan, traLoiFull_AI_AnNinh, fileAnh, listNguois[i], isLuuTam);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangVungCam: " + ex.ToString());
            }
        }
        private void XuLyVungCam(string fileAnh, List<VuKhiChayAI> listNguois, Rectangle recGioiHan, DateTime ngayGio)
        {
            try
            {
                if (listNguois != null && listNguois.Count > 0)
                {
                    //xoa file trong danh sach cach day 60 giay
                    if (listDSCanhBaoVungCams.Count > 0)
                    {
                        List<int> listIndexDeletes = new List<int>();
                        for (int i = 0; i < listDSCanhBaoVungCams.Count; i++)
                        {
                            DSRecAnNinh dsRecAnNinh = listDSCanhBaoVungCams[i];
                            if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBVungCamLienTiep) <= DateTime.Now)
                            {
                                listIndexDeletes.Add(i);
                            }
                        }
                        if (listIndexDeletes.Count > 0)
                        {
                            listIndexDeletes.Sort();
                            for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                            {
                                listDSCanhBaoVungCams.RemoveAt(listIndexDeletes[i]);
                            }
                        }
                    }

                    listFileCoDuLieu_VungCams.TryAdd(fileAnh, fileAnh);

                    int countViPham = 0;
                    for (int i = 0; i < listNguois.Count; i++)
                    {
                        Rectangle recNguoi = new Rectangle(listNguois[i].rec_x, listNguois[i].rec_y, listNguois[i].rec_w, listNguois[i].rec_h);
                        int rec_x_crop = listNguois[i].rec_x + listNguois[i].rec_w * 1 / 5;
                        int rec_y_crop = listNguois[i].rec_y + listNguois[i].rec_h * 1 / 5;
                        int rec_w_crop = listNguois[i].rec_w - listNguois[i].rec_w * 2 / 5;
                        int rec_h_crop = listNguois[i].rec_h - listNguois[i].rec_h * 2 / 5;

                        Rectangle recNguoi_crop = new Rectangle(rec_x_crop, rec_y_crop, rec_w_crop, rec_h_crop);
                        bool isLuuTam = true;

                        if (check2Polygon(hieuUngAIs.polyVungCam, recNguoi_crop))
                        {
                            countViPham++;
                            string fileAnhViPham = fileAnh + "VHVC" + countViPham.ToString() + ".jpg";
                            if (hieuUngAIs.thuatToanVungCam == 0)//nguoi giao voi polyVungCam
                            {
                                isLuuTam = false;
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 100)//su dung pose (khung xuong)
                            {
                                //Bitmap bmp = new Bitmap(Image.FromFile(fileAnh));
                                //Bitmap bmp_crop = configs.CropImage(bmp, recNguoi);
                                //if (bmp_crop != null)
                                //{
                                //    string bmp_crop_string = Convert.ToBase64String(ByteUntils.GetByteArray(bmp_crop));
                                //    string diaChiAPI_BS = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();
                                //    var client_BS = new RestSharp.RestClient(diaChiAPI_BS);

                                //    client_BS.Timeout = 60000;
                                //    var request_BS = new RestSharp.RestRequest
                                //    {
                                //        Resource = "/NhanDangPoseAI" + index.ToString(),
                                //        Method = RestSharp.Method.POST
                                //    };
                                //    ThongTinRequestPose ttRequet_BS = new ThongTinRequestPose();
                                //    ttRequet_BS.fileanh = bmp_crop_string;
                                //    ttRequet_BS.fileanhluu = fileAnhViPham + ".jpg";
                                //    ttRequet_BS.modexuly = 0;
                                //    ttRequet_BS.key = configs.apiPoseKey;

                                //    request_BS.AddJsonBody(ttRequet_BS);

                                //    var responseGiaoThong = client_BS.Execute(request_BS);

                                //    if (responseGiaoThong.StatusCode == System.Net.HttpStatusCode.OK)
                                //    {
                                //        string retStr_BS = responseGiaoThong.Content;

                                //        if (!string.IsNullOrEmpty(retStr_BS) && retStr_BS.Length > 3)
                                //        {
                                //            TraLoiFull_AI_Pose traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose>(retStr_BS);
                                //            List<PoseAI> listBSTraloi = traLoiFull_AI.listPoses;
                                //            for (int j = 0; j < listBSTraloi.Count; j++)
                                //            {
                                //                PoseAI poseAI = listBSTraloi[j];
                                //                //poseAI.left_ankle_x, poseAI.left_ankle_y)
                                //                //int deltaX = Math.Abs(poseAI.left_ankle_x - poseAI.right_ankle_x);
                                //                //int deltaY = Math.Abs(poseAI.left_ankle_y - poseAI.right_ankle_y);
                                //                //Rectangle rec_ankle = configs.GetRectangle(new Point(poseAI.left_ankle_x, poseAI.left_ankle_y), new Point(poseAI.right_ankle_x, poseAI.right_ankle_y));
                                //                //int x_ = (int)(rec_ankle.X - deltaX / 5);
                                //                //if (x_ < 0)
                                //                //    x_ = 0;
                                //                //int y_ = (int)(rec_ankle.Y - deltaY / 5);
                                //                //if (y_ < 0)
                                //                //    y_ = 0;

                                //                //Rectangle rec_ankle_check = new Rectangle(x_, y_, (int)(rec_ankle.Width + 2 * deltaX / 5), (int)(rec_ankle.Height + 2 * deltaY / 5));

                                //                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new Point(poseAI.left_ankle_x, poseAI.left_ankle_y)) || IsPointInPolygon4(hieuUngAIs.polyVungCam, new Point(poseAI.right_ankle_x, poseAI.right_ankle_y)))
                                //                {
                                //                    isLuuTam = false;
                                //                    break;
                                //                }
                                //            }
                                //        }

                                //    }

                                //}
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 1 || hieuUngAIs.thuatToanVungCam == 2)//vùng chân (bottom rec bao quanh giao với vùng cấm)
                            {
                                //rectange bottom giao với poligon vùng cấm
                                //int rec_x_kt = recNguoi.X + (int)(0.25 * recNguoi.Width);
                                //int rec_y_kt = recNguoi.Y + recNguoi.Height - 10;
                                //int rec_w_kt = (int)(0.5*recNguoi.Width);
                                //int rec_h_kt = 10;
                                //Rectangle recNguoi_kt = new Rectangle(rec_x_kt, rec_y_kt, rec_w_kt, rec_h_kt);
                                //if (check2Polygon(hieuUngAIs.polyVungCam, recNguoi_kt))
                                //    isLuuTam = false;

                                //2 điểm đáy của recNguoi nằm trong poligon vùng cấm
                                int x_left = recNguoi.X;
                                int x_right = recNguoi.X + recNguoi.Width;

                                int y_bottom = recNguoi.Y + recNguoi.Height;
                                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new PointF(x_left, y_bottom), new PointF(x_right, y_bottom)))
                                    isLuuTam = false;
                            }

                            //Rectangle recKhoiChay = new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h);
                            //luu tam vao du lieu
                            XuLyVungCam2(fileAnhViPham, ngayGio, recNguoi, recGioiHan, fileAnh, listNguois[i], isLuuTam);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangVungCam: " + ex.ToString());
            }
        }
        bool isDaCBRoiDi = false;
        bool StateIn = false;
        DateTime lastTimeNoPeople = DateTime.MinValue;
        Rectangle LastPeopleInPolygon = Rectangle.Empty;
        string lastImageHasPeople = string.Empty;
        DateTime lastTimeHasPeople = DateTime.Now;
        TraLoiFull_AI_HeadNguoiColor lastRespone = new TraLoiFull_AI_HeadNguoiColor();
        NguoiXeAnswer lastResponePersonVehicle = new NguoiXeAnswer();
        private DateTime lastTimeCBRoiDi = DateTime.UtcNow;
        private void XuLyRoiDi(string fileAnh, List<VuKhiChayAI> listNguois, TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh, Rectangle recGioiHan, DateTime ngayGio)
        {
            try
            {
                bool isInPolygon = false;
                if (listNguois != null && listNguois.Count > 0)
                {
                    for (int i = 0; i < listNguois.Count; i++)
                    {
                        Rectangle recNguoi = new Rectangle(listNguois[i].rec_x, listNguois[i].rec_y, listNguois[i].rec_w, listNguois[i].rec_h);
                        int rec_x_crop = listNguois[i].rec_x + listNguois[i].rec_w * 1 / 5;
                        int rec_y_crop = listNguois[i].rec_y + listNguois[i].rec_h * 1 / 5;
                        int rec_w_crop = listNguois[i].rec_w - listNguois[i].rec_w * 2 / 5;
                        int rec_h_crop = listNguois[i].rec_h - listNguois[i].rec_h * 2 / 5;

                        Rectangle recNguoi_crop = new Rectangle(rec_x_crop, rec_y_crop, rec_w_crop, rec_h_crop);
                        bool isLuuTam = true;

                        if (check2Polygon(hieuUngAIs.polyRoiDi, recNguoi_crop))
                        {
                            isInPolygon = true;
                            isDaCBRoiDi = false;
                            StateIn = true;
                            LastPeopleInPolygon = recNguoi_crop;
                            lastImageHasPeople = fileAnh;
                            lastTimeHasPeople = ngayGio;
                            lastRespone = traLoiFull_AI_AnNinh;
                            break;
                        }
                    }

                }
                if (!isInPolygon)
                {
                    if (StateIn)
                    {
                        lastTimeNoPeople = DateTime.UtcNow;
                        StateIn = false;    
                    }
                    else
                    {
                        if (DateTime.UtcNow.Subtract(lastTimeNoPeople).TotalSeconds > 5)
                        {
                            string fileAnhViPham = fileAnh + "VHRD" + ".jpg";
                            //Push cảnh báo
                            if (DateTime.UtcNow.Subtract(lastTimeCBRoiDi).TotalSeconds > hieuUngAIs.tgKhoaGiua2CBRoiDiLienTiep)
                            {
                                listFileCoDuLieu_RoiDis.TryAdd(fileAnh, fileAnh);
                                isDaCBRoiDi = true;
                                lastTimeCBRoiDi = DateTime.UtcNow;
                                XuLyRoiDi2(fileAnhViPham, lastTimeHasPeople, recGioiHan, lastRespone, fileAnh);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangRoiDi: " + ex.ToString());
            }
        }
        private void XuLyRoiDi2(string fileAnhViPham, DateTime eventDateTime, Rectangle recGioiHan, TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh, string fileAnhGoc)
        {
            try
            {
                //int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                //if (recTN_x < 0)
                //    recTN_x = 0;
                //int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                //if (recTN_y < 0)
                //    recTN_y = 0;
                //int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                //int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                //Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                //if (!isXoaTam)
                //{
                //    //them mới vào danh sách
                //    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                //    tainanKoBienSo.EventDateTime = eventDateTime;
                //    tainanKoBienSo.RecAnNinh = recCanhBao;
                //    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                //    tainanKoBienSo.TenCanhBao = "vungcam";
                //    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                //}

                //fileAnhViPham = fileAnhGoc + "VungCam" + countViPham.ToString() + ".jpg";

                try
                {
                    // Lấy vùng hình chữ nhật bao quanh các điểm
                    Rectangle recCanhBao = GetBoundingRectangle(hieuUngAIs.polyRoiDi);

                    Bitmap bmpNew = new Bitmap(Image.FromFile(fileAnhGoc));
                    if (!File.Exists(fileAnhViPham + ".jpg"))
                    {
                        Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                        if (bmpCropBienSo != null)
                            MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                    }

                    //luu ảnh
                    using (var canvas = Graphics.FromImage(bmpNew))
                    {
                        //canvas.DrawRectangle(penRed, recVungCam);
                        canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                        //canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                        canvas.DrawRectangle(penRed, recCanhBao);
                        canvas.Flush();
                    }

                    //save file
                    MainForm.configs.SaveImage(bmpNew, fileAnhViPham);
                }
                catch (Exception ex)
                {
                    StaticPool.SaveToLogFile(ex.ToString());
                }
                

                

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// Ảnh gốc
                viPham.FileAnh = fileAnhViPham;// Ảnh vẽ hình vi phạm
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = false;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                //viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "roidi";
                viPham.MaSoDiemGS = ChanelIDCamView100;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                //viPham.Confidence = 0.5f;
                viPham.NoiDungCanhBao = "roidi";
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                //viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                //string tenBang = "tblEventVungCam_" + viPham.EventDateTime.ToString("yyyy_MM");
                //string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values ('" +
                //                                                    viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + currentDiemGS.KinhDo.ToString() + "', '" + currentDiemGS.ViDo.ToString() + "')";
                //object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                Int64 idEvent = 0;
                //if (ob != null)
                {
                    idEvent = Int64.Parse("0");

                    //luu thong tin vao bang temp
                    //string commandTemp = "insert into tblEventTempVungCam (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + currentDiemGS.KinhDo.ToString() + "', '" + currentDiemGS.ViDo.ToString() + "')";

                    //MainForm.configs.ExecuteCommand(commandTemp);

                    //if (idEvent > 0 && !isXoaTam)
                    {
                        KetQuaObjectAI kqRoiDi = new KetQuaObjectAI();
                        kqRoiDi.IndexCam = currentCamera.ID;
                        kqRoiDi.TenCam = tenCameras;
                        kqRoiDi.MaSoDiemGS = ChanelIDCamView100;
                        kqRoiDi.KinhDo = hieuUngAIs.kinhDo;
                        kqRoiDi.ViDo = hieuUngAIs.viDo;
                        kqRoiDi.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqRoiDi.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqRoiDi.IsDoiChieuOK = false;
                        kqRoiDi.RecCanhBao = Rectangle.Empty;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqRoiDi.LoaiBaoCao = "roi_di";
                        kqRoiDi.TenDoiTuong = "";
                        kqRoiDi.FileAnhTrungKhop = "";

                        kqRoiDi.FileAnh = fileAnhViPham;

                        kqRoiDi.PathImageAIObj = fileAnhViPham + ".jpg";
                        if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqRoiDi.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }

                        kqRoiDi.PathImageToanCanh = fileAnhGoc;
                        kqRoiDi.PathImageToanCanhVeHinh = fileAnhViPham;

                        kqRoiDi.LoiViPham = "RoiDi";
                        kqRoiDi.IdEvent = idEvent;

                        if (NhanDangRoiDiCompleteEvent != null)
                        {
                            NhanDangRoiDiCompleteEvent(this, kqRoiDi);
                        }

                        #region đẩy dữ liệu về máy chủ FTP
                        if (allowSyncImageToServer)
                        {
                            List<string> listFtpFiles = new List<string>();
                            if (!string.IsNullOrEmpty(kqRoiDi.PathImageAIObj) && File.Exists(kqRoiDi.PathImageAIObj))
                                listFtpFiles.Add(kqRoiDi.PathImageAIObj);
                            if (!string.IsNullOrEmpty(kqRoiDi.PathImageToanCanh) && File.Exists(kqRoiDi.PathImageToanCanh))
                                listFtpFiles.Add(kqRoiDi.PathImageToanCanh);
                            if (!string.IsNullOrEmpty(kqRoiDi.PathImageToanCanhVeHinh) && File.Exists(kqRoiDi.PathImageToanCanhVeHinh))
                                listFtpFiles.Add(kqRoiDi.PathImageToanCanhVeHinh);

                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyRoiDi error: " + ex.ToString());
            }
        }
        private void XuLyRoiDi(string fileAnh, List<VuKhiChayAI> listNguois, NguoiXeAnswer traLoiFull_AI_AnNinh, Rectangle recGioiHan, DateTime ngayGio)
        {
            try
            {
                bool isInPolygon = false;
                if (listNguois != null && listNguois.Count > 0)
                {
                    for (int i = 0; i < listNguois.Count; i++)
                    {
                        Rectangle recNguoi = new Rectangle(listNguois[i].rec_x, listNguois[i].rec_y, listNguois[i].rec_w, listNguois[i].rec_h);
                        int rec_x_crop = listNguois[i].rec_x + listNguois[i].rec_w * 1 / 5;
                        int rec_y_crop = listNguois[i].rec_y + listNguois[i].rec_h * 1 / 5;
                        int rec_w_crop = listNguois[i].rec_w - listNguois[i].rec_w * 2 / 5;
                        int rec_h_crop = listNguois[i].rec_h - listNguois[i].rec_h * 2 / 5;

                        Rectangle recNguoi_crop = new Rectangle(rec_x_crop, rec_y_crop, rec_w_crop, rec_h_crop);
                        bool isLuuTam = true;

                        if (check2Polygon(hieuUngAIs.polyRoiDi, recNguoi_crop))
                        {
                            isInPolygon = true;
                            isDaCBRoiDi = false;
                            StateIn = true;
                            LastPeopleInPolygon = recNguoi_crop;
                            lastImageHasPeople = fileAnh;
                            lastTimeHasPeople = ngayGio;
                            lastResponePersonVehicle = traLoiFull_AI_AnNinh;
                            break;
                        }
                    }

                }
                if (!isInPolygon)
                {
                    if (StateIn)
                    {
                        lastTimeNoPeople = DateTime.UtcNow;
                        StateIn = false;
                    }
                    else
                    {
                        if (DateTime.UtcNow.Subtract(lastTimeNoPeople).TotalSeconds > 5)
                        {
                            string fileAnhViPham = fileAnh + "VHRD" + ".jpg";
                            //Push cảnh báo
                            if (DateTime.UtcNow.Subtract(lastTimeCBRoiDi).TotalSeconds > hieuUngAIs.tgKhoaGiua2CBRoiDiLienTiep)
                            {
                                listFileCoDuLieu_RoiDis.TryAdd(fileAnh, fileAnh);
                                isDaCBRoiDi = true;
                                lastTimeCBRoiDi = DateTime.UtcNow;
                                XuLyRoiDi2(fileAnhViPham, lastTimeHasPeople, recGioiHan, lastResponePersonVehicle, fileAnh);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangRoiDi: " + ex.ToString());
            }
        }
        /// <summary>
        /// Sử dụng model AI người xe
        /// </summary>
        /// <param name="fileAnhViPham"></param>
        /// <param name="eventDateTime"></param>
        /// <param name="recGioiHan"></param>
        /// <param name="traLoiFull_AI_AnNinh"></param>
        /// <param name="fileAnhGoc"></param>
        private void XuLyRoiDi2(string fileAnhViPham, DateTime eventDateTime, Rectangle recGioiHan, NguoiXeAnswer traLoiFull_AI_AnNinh, string fileAnhGoc)
        {
            try
            {
                //int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                //if (recTN_x < 0)
                //    recTN_x = 0;
                //int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                //if (recTN_y < 0)
                //    recTN_y = 0;
                //int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                //int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                //Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                //if (!isXoaTam)
                //{
                //    //them mới vào danh sách
                //    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                //    tainanKoBienSo.EventDateTime = eventDateTime;
                //    tainanKoBienSo.RecAnNinh = recCanhBao;
                //    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                //    tainanKoBienSo.TenCanhBao = "vungcam";
                //    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                //}

                //fileAnhViPham = fileAnhGoc + "VungCam" + countViPham.ToString() + ".jpg";

                try
                {
                    // Lấy vùng hình chữ nhật bao quanh các điểm
                    Rectangle recCanhBao = GetBoundingRectangle(hieuUngAIs.polyRoiDi);

                    Bitmap bmpNew = new Bitmap(Image.FromFile(fileAnhGoc));
                    if (!File.Exists(fileAnhViPham + ".jpg"))
                    {
                        Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                        if (bmpCropBienSo != null)
                            MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                    }

                    //luu ảnh
                    using (var canvas = Graphics.FromImage(bmpNew))
                    {
                        //canvas.DrawRectangle(penRed, recVungCam);
                        canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                        //canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                        canvas.DrawRectangle(penRed, recCanhBao);
                        canvas.Flush();
                    }

                    //save file
                    MainForm.configs.SaveImage(bmpNew, fileAnhViPham);
                }
                catch (Exception ex)
                {
                    StaticPool.SaveToLogFile(ex.ToString());
                }




                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// Ảnh gốc
                viPham.FileAnh = fileAnhViPham;// Ảnh vẽ hình vi phạm
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = false;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                //viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "roidi";
                viPham.MaSoDiemGS = ChanelIDCamView100;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                //viPham.Confidence = 0.5f;
                viPham.NoiDungCanhBao = "roidi";
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                Int64 idEvent = 0;
                //if (ob != null)
                {
                    idEvent = Int64.Parse("0");

                    //luu thong tin vao bang temp
                    //string commandTemp = "insert into tblEventTempVungCam (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + currentDiemGS.KinhDo.ToString() + "', '" + currentDiemGS.ViDo.ToString() + "')";

                    //MainForm.configs.ExecuteCommand(commandTemp);

                    //if (idEvent > 0 && !isXoaTam)
                    {
                        KetQuaObjectAI kqRoiDi = new KetQuaObjectAI();
                        kqRoiDi.IndexCam = currentCamera.ID;
                        kqRoiDi.TenCam = tenCameras;
                        kqRoiDi.MaSoDiemGS = ChanelIDCamView100;
                        kqRoiDi.KinhDo = hieuUngAIs.kinhDo;
                        kqRoiDi.ViDo = hieuUngAIs.viDo;
                        kqRoiDi.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqRoiDi.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqRoiDi.IsDoiChieuOK = false;
                        kqRoiDi.RecCanhBao = Rectangle.Empty;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqRoiDi.LoaiBaoCao = "roi_di";
                        kqRoiDi.TenDoiTuong = "";
                        kqRoiDi.FileAnhTrungKhop = "";

                        kqRoiDi.FileAnh = fileAnhViPham;

                        kqRoiDi.PathImageAIObj = fileAnhViPham + ".jpg";
                        if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqRoiDi.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }

                        kqRoiDi.PathImageToanCanh = fileAnhGoc;
                        kqRoiDi.PathImageToanCanhVeHinh = fileAnhViPham;

                        kqRoiDi.LoiViPham = "RoiDi";
                        kqRoiDi.IdEvent = idEvent;

                        if (NhanDangRoiDiCompleteEvent != null)
                        {
                            NhanDangRoiDiCompleteEvent(this, kqRoiDi);
                        }

                        #region đẩy dữ liệu về máy chủ FTP
                        if (allowSyncImageToServer)
                        {
                            List<string> listFtpFiles = new List<string>();
                            if (!string.IsNullOrEmpty(kqRoiDi.PathImageAIObj) && File.Exists(kqRoiDi.PathImageAIObj))
                                listFtpFiles.Add(kqRoiDi.PathImageAIObj);
                            if (!string.IsNullOrEmpty(kqRoiDi.PathImageToanCanh) && File.Exists(kqRoiDi.PathImageToanCanh))
                                listFtpFiles.Add(kqRoiDi.PathImageToanCanh);
                            if (!string.IsNullOrEmpty(kqRoiDi.PathImageToanCanhVeHinh) && File.Exists(kqRoiDi.PathImageToanCanhVeHinh))
                                listFtpFiles.Add(kqRoiDi.PathImageToanCanhVeHinh);

                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyRoiDi error: " + ex.ToString());
            }
        }
        Rectangle GetBoundingRectangle(List<Point> points)
        {
            int minX = points.Min(p => p.X);
            int minY = points.Min(p => p.Y);
            int maxX = points.Max(p => p.X);
            int maxY = points.Max(p => p.Y);

            return new Rectangle(minX, minY, maxX - minX, maxY - minY);
        }

        #region check polygon
        public bool check2Polygon(List<Point> listPoint, Rectangle rec)
        {
            try
            {
                bool ketQua = false;
                List<List<IntPoint>> subj = new List<List<IntPoint>>(1);
                subj.Add(new List<IntPoint>(listPoint.Count));
                for (int i = 0; i < listPoint.Count; i++)
                {
                    subj[0].Add(new IntPoint(listPoint[i].X, listPoint[i].Y));
                }

                List<List<IntPoint>> clip = new List<List<IntPoint>>(1);
                clip.Add(new List<IntPoint>(4));
                clip[0].Add(new IntPoint(rec.X, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y + rec.Height));
                clip[0].Add(new IntPoint(rec.X, rec.Y + rec.Height));

                List<List<IntPoint>> solution = new List<List<IntPoint>>();

                Clipper c = new Clipper();
                c.AddPaths(subj, PolyType.ptSubject, true);
                c.AddPaths(clip, PolyType.ptClip, true);
                c.Execute(ClipType.ctIntersection, solution, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
                if (solution.Count != 0)
                {
                    ketQua = true;
                }
                return ketQua;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Determines if the given point is inside the polygon
        /// </summary>
        /// <param name="polygon">the vertices of polygon</param>
        /// <param name="testPoint">the given point</param>
        /// <returns>true if the point is inside the polygon; otherwise, false</returns>
        public bool IsPointInPolygon4(List<Point> polygon, PointF testPoint)
        {
            bool result = false;
            int j = polygon.Count() - 1;
            for (int i = 0; i < polygon.Count(); i++)
            {
                if (polygon[i].Y < testPoint.Y && polygon[j].Y >= testPoint.Y || polygon[j].Y < testPoint.Y && polygon[i].Y >= testPoint.Y)
                {
                    if (polygon[i].X + (testPoint.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < testPoint.X)
                    {
                        result = !result;
                    }
                }
                j = i;
            }
            return result;
        }
        public bool IsPointInPolygon4(List<Point> polygon, PointF testPoint1, PointF testPoint2)
        {
            bool result1 = false;
            bool result2 = false;

            int j = polygon.Count() - 1;
            for (int i = 0; i < polygon.Count(); i++)
            {
                if (polygon[i].Y < testPoint1.Y && polygon[j].Y >= testPoint1.Y || 
                    polygon[j].Y < testPoint1.Y && polygon[i].Y >= testPoint1.Y)
                {
                    if (polygon[i].X + (testPoint1.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < testPoint1.X)
                    {
                        result1 = !result1;
                    }
                }
                if (polygon[i].Y < testPoint2.Y && polygon[j].Y >= testPoint2.Y || 
                    polygon[j].Y < testPoint2.Y && polygon[i].Y >= testPoint2.Y)
                {
                    if (polygon[i].X + (testPoint2.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < testPoint2.X)
                    {
                        result2 = !result2;
                    }
                }
                j = i;
            }

            if (result1 && result2)
                return true;
            else
                return false;
        }
        #endregion

        List<DSRecAnNinh> listDSCanhBaoVungCams = new List<DSRecAnNinh>();

        private void XuLyVungCam2(string fileAnhViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh, string fileAnhGoc, VuKhiChayAI vuKhiChayAI, bool isXoaTam)
        {
            try
            {
                int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                if (recTN_x < 0)
                    recTN_x = 0;
                int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                if (recTN_y < 0)
                    recTN_y = 0;
                int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                //xử lý trùng lập toa do                
                if (listDSCanhBaoVungCams.Count > 0)
                {
                    for (int i = 0; i < listDSCanhBaoVungCams.Count; i++)
                    {
                        DSRecAnNinh tainanKoBienSo = listDSCanhBaoVungCams[i];

                        if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                        {
                            lyDoBoBienSo = "recAnNinh trung lap";
                            listDSCanhBaoVungCams[i].EventDateTime = DateTime.Now;
                            isXoaTam = true;
                            break;
                        }

                    }
                }

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    tainanKoBienSo.EventDateTime = eventDateTime;
                    tainanKoBienSo.RecAnNinh = recCanhBao;
                    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    tainanKoBienSo.TenCanhBao = "vungcam";
                    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                }

                //fileAnhViPham = fileAnhGoc + "VungCam" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = new Bitmap(Image.FromFile(fileAnhGoc));
                if (!File.Exists(fileAnhViPham + ".jpg"))
                {
                    Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                    if (bmpCropBienSo != null)
                        MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                }

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                    //canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// Ảnh gốc
                viPham.FileAnh = fileAnhViPham;// Ảnh vẽ hình vi phạm
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "vungcam";
                viPham.MaSoDiemGS = ChanelIDCamView100;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                //viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                string tenBang = "tblEventVungCam_" + viPham.EventDateTime.ToString("yyyy_MM");
                string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values ('" + 
                                                                    viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + ChanelIDCamView100 + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";
                object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                Int64 idEvent = 0;
                if (ob != null)
                {
                    idEvent = Int64.Parse(ob.ToString());

                    //luu thong tin vao bang temp
                    string commandTemp = "insert into tblEventTempVungCam (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + ChanelIDCamView100 + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";

                    MainForm.configs.ExecuteCommand(commandTemp);

                    if (idEvent > 0 && !isXoaTam)
                    {
                        KetQuaObjectAI kqVungCam = new KetQuaObjectAI();
                        kqVungCam.IndexCam = currentCamera.ID;
                        kqVungCam.TenCam = tenCameras;
                        kqVungCam.MaSoDiemGS = ChanelIDCamView100;
                        kqVungCam.KinhDo = hieuUngAIs.kinhDo;
                        kqVungCam.ViDo = hieuUngAIs.viDo;
                        kqVungCam.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqVungCam.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqVungCam.IsDoiChieuOK = false;
                        kqVungCam.RecCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqVungCam.LoaiBaoCao = "vung_cam";
                        kqVungCam.TenDoiTuong = "";
                        kqVungCam.FileAnhTrungKhop = "";

                        kqVungCam.FileAnh = fileAnhViPham;

                        kqVungCam.PathImageAIObj = fileAnhViPham + ".jpg";
                        if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqVungCam.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }

                        kqVungCam.PathImageToanCanh = fileAnhGoc;
                        kqVungCam.PathImageToanCanhVeHinh = fileAnhViPham;

                        kqVungCam.LoiViPham = "VungCam";
                        kqVungCam.IdEvent = idEvent;

                        if(NhanDangVungCamCompleteEvent != null)
                        {
                            NhanDangVungCamCompleteEvent(this, kqVungCam);
                        }

                        #region đẩy dữ liệu về máy chủ FTP
                        if (allowSyncImageToServer)
                        {
                            List<string> listFtpFiles = new List<string>();
                            if (!string.IsNullOrEmpty(kqVungCam.PathImageAIObj) && File.Exists(kqVungCam.PathImageAIObj))
                                listFtpFiles.Add(kqVungCam.PathImageAIObj);
                            if (!string.IsNullOrEmpty(kqVungCam.PathImageToanCanh) && File.Exists(kqVungCam.PathImageToanCanh))
                                listFtpFiles.Add(kqVungCam.PathImageToanCanh);
                            if (!string.IsNullOrEmpty(kqVungCam.PathImageToanCanhVeHinh) && File.Exists(kqVungCam.PathImageToanCanhVeHinh))
                                listFtpFiles.Add(kqVungCam.PathImageToanCanhVeHinh);

                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyVungCam error: " + ex.ToString());
            }
        }
        private void XuLyVungCam2(string fileAnhViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, string fileAnhGoc, VuKhiChayAI vuKhiChayAI, bool isXoaTam)
        {
            try
            {
                int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                if (recTN_x < 0)
                    recTN_x = 0;
                int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                if (recTN_y < 0)
                    recTN_y = 0;
                int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                //xử lý trùng lập toa do                
                if (listDSCanhBaoVungCams.Count > 0)
                {
                    for (int i = 0; i < listDSCanhBaoVungCams.Count; i++)
                    {
                        DSRecAnNinh tainanKoBienSo = listDSCanhBaoVungCams[i];

                        if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                        {
                            lyDoBoBienSo = "recAnNinh trung lap";
                            listDSCanhBaoVungCams[i].EventDateTime = DateTime.Now;
                            isXoaTam = true;
                            break;
                        }

                    }
                }

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    tainanKoBienSo.EventDateTime = eventDateTime;
                    tainanKoBienSo.RecAnNinh = recCanhBao;
                    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    tainanKoBienSo.TenCanhBao = "vungcam";
                    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                }

                //fileAnhViPham = fileAnhGoc + "VungCam" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = new Bitmap(Image.FromFile(fileAnhGoc));
                if (!File.Exists(fileAnhViPham + ".jpg"))
                {
                    Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                    if (bmpCropBienSo != null)
                        MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                }

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                    //canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// Ảnh gốc
                viPham.FileAnh = fileAnhViPham;// Ảnh vẽ hình vi phạm
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "vungcam";
                viPham.MaSoDiemGS = ChanelIDCamView100;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.TraLoiFullAI = "[]";
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                //viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                string tenBang = "tblEventVungCam_" + viPham.EventDateTime.ToString("yyyy_MM");
                string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values ('" +
                                                                    viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + ChanelIDCamView100 + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";
                object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                Int64 idEvent = 0;
                if (ob != null)
                {
                    idEvent = Int64.Parse(ob.ToString());

                    //luu thong tin vao bang temp
                    string commandTemp = "insert into tblEventTempVungCam (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + ChanelIDCamView100 + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";

                    MainForm.configs.ExecuteCommand(commandTemp);

                    if (idEvent > 0 && !isXoaTam)
                    {
                        KetQuaObjectAI kqVungCam = new KetQuaObjectAI();
                        kqVungCam.IndexCam = currentCamera.ID;
                        kqVungCam.TenCam = tenCameras;
                        kqVungCam.MaSoDiemGS = ChanelIDCamView100;
                        kqVungCam.KinhDo = hieuUngAIs.kinhDo;
                        kqVungCam.ViDo = hieuUngAIs.viDo;
                        kqVungCam.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqVungCam.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqVungCam.IsDoiChieuOK = false;
                        kqVungCam.RecCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqVungCam.LoaiBaoCao = "vung_cam";
                        kqVungCam.TenDoiTuong = "";
                        kqVungCam.FileAnhTrungKhop = "";

                        kqVungCam.FileAnh = fileAnhViPham;

                        kqVungCam.PathImageAIObj = fileAnhViPham + ".jpg";
                        if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqVungCam.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }

                        kqVungCam.PathImageToanCanh = fileAnhGoc;
                        kqVungCam.PathImageToanCanhVeHinh = fileAnhViPham;

                        kqVungCam.LoiViPham = "VungCam";
                        kqVungCam.IdEvent = idEvent;

                        if (NhanDangVungCamCompleteEvent != null)
                        {
                            NhanDangVungCamCompleteEvent(this, kqVungCam);
                        }

                        #region đẩy dữ liệu về máy chủ FTP
                        if (allowSyncImageToServer)
                        {
                            List<string> listFtpFiles = new List<string>();
                            if (!string.IsNullOrEmpty(kqVungCam.PathImageAIObj) && File.Exists(kqVungCam.PathImageAIObj))
                                listFtpFiles.Add(kqVungCam.PathImageAIObj);
                            if (!string.IsNullOrEmpty(kqVungCam.PathImageToanCanh) && File.Exists(kqVungCam.PathImageToanCanh))
                                listFtpFiles.Add(kqVungCam.PathImageToanCanh);
                            if (!string.IsNullOrEmpty(kqVungCam.PathImageToanCanhVeHinh) && File.Exists(kqVungCam.PathImageToanCanhVeHinh))
                                listFtpFiles.Add(kqVungCam.PathImageToanCanhVeHinh);

                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyVungCam error: " + ex.ToString());
            }
        }
        #endregion

        #region Task nhan dang AI khói cháy

        private void NhanDangAIKhoiChay(string anhChupYeuCauNDKhoiChay, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                Interlocked.Increment(ref numOfHeadTask);


                LogInfo_Debug("CAM " + currentCamera.ID + "-" + currentCamera.Name + " start NDKhoiChay, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                #region send request to AI SERVER
                string diaChiAPI = "http://" + MainForm.configs.apiVuKhiIP + ":" + MainForm.configs.apiVuKhiPort.ToString();
                var client = new RestSharp.RestClient(diaChiAPI);
                client.Timeout = 5000;

                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangKhoiChayAI",
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestKhoiChay ttRequet = new ThongTinRequestKhoiChay();

                ttRequet.fileanh = anhChupYeuCauNDKhoiChay;

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                ttRequet.object_w_min = 0;
                ttRequet.object_w_max = 0;
                ttRequet.object_h_min = 0;
                ttRequet.object_h_max = 0;
                ttRequet.key = MainForm.configs.apiVuKhiKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_KhoiChay>(retStr);
                        if (traLoiFull_AI_AnNinh.message == "ok")
                        {
                            List<VuKhiChayAI> listKhoiChays = traLoiFull_AI_AnNinh.ketquaNDKhoiChay;
                            if (listKhoiChays != null && listKhoiChays.Count > 0)
                            {
                                lastTimeCoChay = DateTime.UtcNow;
                                List<Rectangle> listRecKhoiChays = new List<Rectangle>();

                                for (int i = 0; i < listKhoiChays.Count; i++)
                                {
                                    if (listKhoiChays[i].tennhan == "fire" || listKhoiChays[i].tennhan == "smoke")
                                    {
                                        listRecKhoiChays.Add(new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h));
                                    }
                                }

                                int countViPham = 0;
                                for (int i = 0; i < listKhoiChays.Count; i++)
                                {
                                    if (listKhoiChays[i].tennhan == "fire" || listKhoiChays[i].tennhan == "smoke")
                                    {
                                        countViPham++;
                                        Rectangle recKhoiChay = new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h);
                                        //luu tam vao du lieu
                                        XuLyKhoiChay(countViPham, ngayGio, recKhoiChay, recGioiHan, listRecKhoiChays, traLoiFull_AI_AnNinh, anhChupYeuCauNDKhoiChay, listKhoiChays[i]);
                                    }
                                }
                            }
                        }
                    }
                }

                LogInfo_Debug("CAM " + currentCamera.ID + "-" + currentCamera.Name + " end NDNGUOI, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangAINguoi error: " + ex.ToString());
            }
            finally
            {
                Interlocked.Decrement(ref numOfHeadTask);
            }
        }

        //List<DSRecAnNinh> listDSCanhBaoKhoiChays = new List<DSRecAnNinh>();

        private void XuLyKhoiChay(int countViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, List<Rectangle> listRecTaiNans, TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh, string fileAnhGoc, VuKhiChayAI vuKhiChayAI)
        {
            try
            {
                int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                if (recTN_x < 0)
                    recTN_x = 0;
                int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                if (recTN_y < 0)
                    recTN_y = 0;
                int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                //List<KetQuaKhuonMat> listKQViPhams = new List<KetQuaKhuonMat>();
                bool isXoaTam = false;
                string lyDoBoBienSo = "";
                //xử lý trùng lập toa do                
                //if (listDSCanhBaoKhoiChays.Count > 0)
                //{
                //    for (int i = 0; i < listDSCanhBaoKhoiChays.Count; i++)
                //    {
                //        DSRecAnNinh tainanKoBienSo = listDSCanhBaoKhoiChays[i];
                //        if (tainanKoBienSo.TenCanhBao == vuKhiChayAI.tennhan)
                //        {
                //            if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                //            {
                //                lyDoBoBienSo = "recAnNinh trung lap";
                //                listDSCanhBaoKhoiChays[i].EventDateTime = DateTime.Now;
                //                isXoaTam = true;
                //                break;
                //            }
                //        }
                //    }
                //}

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                    //DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    //tainanKoBienSo.EventDateTime = eventDateTime;
                    //tainanKoBienSo.RecAnNinh = recCanhBao;
                    //tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    //tainanKoBienSo.TenCanhBao = vuKhiChayAI.tennhan;
                    //listDSCanhBaoKhoiChays.Add(tainanKoBienSo);
                }

                string fileAnhViPham = fileAnhGoc + "KhoiChay" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = new Bitmap(Image.FromFile(fileAnhGoc));
                Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                if (bmpCropBienSo != null)
                    MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    //canvas.DrawPolygon(penRed, listPointVungCam.ToArray());
                    canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;
                viPham.FileAnh = fileAnhViPham;
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.MaSoDiemGS = ChanelIDCamView100;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                string tenBang = "tblEventKhoiChay_" + viPham.EventDateTime.ToString("yyyy_MM");
                string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values ('" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + viPham.MaSoDiemGS + ", " + viPham.MaSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + $"', N'{MainForm.configs.ipMayTinh}', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";
                object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                Int64 idEvent = 0;
                if (ob != null)
                {
                    idEvent = Int64.Parse(ob.ToString());

                    //luu thong tin vao bang temp
                    string commandTemp = "insert into tblEventTempKhoiChay (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + viPham.MaSoDiemGS + ", " + viPham.MaSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + $"', N'{MainForm.configs.ipMayTinh}', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";

                    MainForm.configs.ExecuteCommand(commandTemp);

                    //ghi hình
                    Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, viPham.FileAnh + ".mp4"));

                    if (idEvent > 0)
                    {

                        #region đẩy dữ liệu về máy chủ quản lý tập trung
                        //if (Configuration.IPMayChu != "")
                        //{
                        //    isKhongDayVideoVeServers[index] = false;

                        //    DayDuLieuVeTrungTam ttRequet = new DayDuLieuVeTrungTam();
                        //    //string tenBang = "tblEventRL_" + ngayGio.Year.ToString() + "_" + ngayGio.Month.ToString();
                        //    //commandString = commandString.Replace("tblEvent", tenBang);
                        //    ttRequet.commandMaHoa = CryptorEngine.Encrypt(commandString, true);
                        //    ttRequet.vehicleImagePath = vehicleImagePath;
                        //    Task.Run(() => configs.InsertCommandTrungTam(ttRequet, hieuUngAIs.maSoDiemGS));
                        //}
                        #endregion

                        KetQuaObjectAI kqKhoiChay = new KetQuaObjectAI();
                        kqKhoiChay.IndexCam = currentCamera.ID;
                        kqKhoiChay.TenCam = tenCameras;//currentCamera.TextOverlay;
                        kqKhoiChay.MaSoDiemGS = ChanelIDCamView100;
                        kqKhoiChay.KinhDo = hieuUngAIs.kinhDo;
                        kqKhoiChay.ViDo = hieuUngAIs.viDo;
                        kqKhoiChay.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqKhoiChay.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqKhoiChay.IsDoiChieuOK = false;
                        //kqKhuonMat.recCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqKhoiChay.LoaiBaoCao = "khoi_chay";
                        kqKhoiChay.TenDoiTuong = "";
                        kqKhoiChay.FileAnhTrungKhop = "";
                        kqKhoiChay.FileAnh = fileAnhViPham;
                        if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqKhoiChay.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");

                        }
                        kqKhoiChay.PathImageAIObj = fileAnhViPham + ".jpg";
                        kqKhoiChay.PathImageToanCanh = fileAnhGoc;
                        kqKhoiChay.PathImageToanCanhVeHinh = fileAnhViPham;
                        kqKhoiChay.LoiViPham = vuKhiChayAI.tennhan;
                        kqKhoiChay.IdEvent = idEvent;

                        if (NhanDangKhoiChayCompleteEvent != null)
                        {
                            NhanDangKhoiChayCompleteEvent(this, kqKhoiChay);
                        }

                        #region đẩy dữ liệu về máy chủ FTP
                        if (allowSyncImageToServer)
                        {
                            List<string> listFtpFiles = new List<string>();
                            if (!string.IsNullOrEmpty(kqKhoiChay.PathImageAIObj) && File.Exists(kqKhoiChay.PathImageAIObj))
                                listFtpFiles.Add(kqKhoiChay.PathImageAIObj);
                            if (!string.IsNullOrEmpty(kqKhoiChay.PathImageToanCanh) && File.Exists(kqKhoiChay.PathImageToanCanh))
                                listFtpFiles.Add(kqKhoiChay.PathImageToanCanh);
                            if (!string.IsNullOrEmpty(kqKhoiChay.PathImageToanCanhVeHinh) && File.Exists(kqKhoiChay.PathImageToanCanhVeHinh))
                                listFtpFiles.Add(kqKhoiChay.PathImageToanCanhVeHinh);

                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region xuly Nga
        List<DSRecAnNinh>[] listDSCanhBaoNgas = new List<DSRecAnNinh>[] { new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>() };

        private async Task nhanDangNga(string anhChupYeuCauNDNga, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                int index = 0;

                //KhuonMatTuDong kmtd = new KhuonMatTuDong();

                //kmtd.index = index;
                //kmtd.ngayGio = bienSoInfor.ngayGio;
                //kmtd.cameraidTruyenveView100 = configs.cameras[index].ID;
                string fileAnh = anhChupYeuCauNDNga;
                //kmtd.fileAnhAI = fileAnh;

                string diaChiAPI = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();

                var client = new RestSharp.RestClient(diaChiAPI);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangPoseAI" + index.ToString(),
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestPose ttRequet = new ThongTinRequestPose();
                //if (configs.isSuDungAnhBitmap)
                //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                //else
                //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                ttRequet.fileanh = fileAnh;
                ttRequet.fileanhluu = fileAnh;
                //ttRequet.rec_gh_x = recGioiHan.X;
                //ttRequet.rec_gh_y = recGioiHan.Y;
                //ttRequet.rec_gh_w = recGioiHan.Width;
                //ttRequet.rec_gh_h = recGioiHan.Height;
                //ttRequet.plate_w_min = configs.cameras[index].MinPlateWidth;
                //ttRequet.plate_w_max = configs.cameras[index].MaxPlateWidth;
                //ttRequet.plate_h_min = configs.cameras[index].MinPlateHeight;
                //ttRequet.plate_h_max = configs.cameras[index].MaxPlateHeight;
                //modexuly : 0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam (trên ảnh lớn), 2- phát hiện ngã/nằm sử dụng ảnh người only đã crop
                ttRequet.modexuly = 1;
                ttRequet.key = MainForm.configs.apiPoseKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_Pose_Nga traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose_Nga>(retStr);
                        List<PoseAI_Nga> listNgas = traLoiFull_AI_AnNinh.listPoses;
                        if (listNgas != null && listNgas.Count > 0)
                        {
                            //xoa file trong danh sach cach day 60 giay
                            if (listDSCanhBaoNgas[index].Count > 0)
                            {
                                List<int> listIndexDeletes = new List<int>();
                                for (int i = 0; i < listDSCanhBaoNgas[index].Count; i++)
                                {
                                    DSRecAnNinh dsRecAnNinh = listDSCanhBaoNgas[index][i];
                                    if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBNgaLienTiep) <= DateTime.Now)
                                    {
                                        listIndexDeletes.Add(i);
                                    }
                                }
                                if (listIndexDeletes.Count > 0)
                                {
                                    listIndexDeletes.Sort();
                                    for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                                    {
                                        listDSCanhBaoNgas[index].RemoveAt(listIndexDeletes[i]);
                                    }
                                }
                            }

                            listFileCoDuLieu_Ngas.TryAdd(anhChupYeuCauNDNga, anhChupYeuCauNDNga);

                            List<Rectangle> listRecNgas = new List<Rectangle>();

                            for (int i = 0; i < listNgas.Count; i++)
                            {
                                listRecNgas.Add(new Rectangle(listNgas[i].recx, listNgas[i].recy, listNgas[i].recw, listNgas[i].rech));
                            }

                            int countViPham = 0;
                            for (int i = 0; i < listNgas.Count; i++)
                            {
                                countViPham++;
                                Rectangle recNga = new Rectangle(listNgas[i].recx, listNgas[i].recy, listNgas[i].recw, listNgas[i].rech);
                                //luu tam vao du lieu
                                XuLyNga(index, countViPham, ngayGio, recNga, recGioiHan, listRecNgas, traLoiFull_AI_AnNinh, fileAnh, listNgas[i]);

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
        private async Task nhanDangNga_Nguoi_Only(string anhChupYeuCauNDNga, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                int index = 0;

                //KhuonMatTuDong kmtd = new KhuonMatTuDong();

                //kmtd.index = index;
                //kmtd.ngayGio = bienSoInfor.ngayGio;
                //kmtd.cameraidTruyenveView100 = configs.cameras[index].ID;
                string fileAnh = anhChupYeuCauNDNga;
                //kmtd.fileAnhAI = fileAnh;

                string diaChiAPI = "http://" + MainForm.configs.apiHeadIP + ":" + MainForm.configs.apiHeadPort.ToString();

                var client = new RestSharp.RestClient(diaChiAPI);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangHeadNguoiColorAI" + index.ToString(),
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestVuKhiChay ttRequet = new ThongTinRequestVuKhiChay();
                //if (configs.isSuDungAnhBitmap)
                //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                //else
                //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                ttRequet.fileanh = fileAnh;

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                //ttRequet.plate_w_min = configs.cameras[index].MinPlateWidth;
                //ttRequet.plate_w_max = configs.cameras[index].MaxPlateWidth;
                //ttRequet.plate_h_min = configs.cameras[index].MinPlateHeight;
                //ttRequet.plate_h_max = configs.cameras[index].MaxPlateHeight;
                //modexuly : 0-head + nguoi, 1-Head only, 2-Nguoi only, 3-ColorAI only
                ttRequet.modexuly = 2;
                ttRequet.key = MainForm.configs.apiHeadKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_HeadNguoiColor>(retStr);
                        List<VuKhiChayAI> listNguois = traLoiFull_AI_AnNinh.listNguois;
                        if (listNguois != null && listNguois.Count > 0)
                        {
                            Bitmap anhGoc = new Bitmap(Image.FromFile(fileAnh));
                            int countanhluu = 1;
                            //loai bỏ các trường hợp người đứng tỷ lệ height > 2*width
                            for (int j = 0; j < listNguois.Count; j++)
                            {
                                if (listNguois[j].rec_h > 2 * listNguois[j].rec_w)
                                {

                                }
                                else
                                {
                                    double delta_w = listNguois[j].rec_w * 0.15;
                                    double delta_h = listNguois[j].rec_h * 0.15;

                                    Rectangle rec = new Rectangle((int)(listNguois[j].rec_x - delta_w), (int)(listNguois[j].rec_y - delta_h), (int)(listNguois[j].rec_w + 2 * delta_w), (int)(listNguois[j].rec_h + 2 * delta_h));
                                    //loai bo các trường hợp sát khung ảnh                              
                                    if (rec.X > 0 && rec.Y > 0 && (rec.X + rec.Width < anhGoc.Width) && (rec.Y + rec.Height < anhGoc.Height))
                                    {
                                        //đưa vào nhận dạng ngã
                                        Bitmap anhNguoiOnly = MainForm.configs.CropImage(anhGoc, rec);

                                        if (anhNguoiOnly != null)
                                        {
                                            MainForm.configs.SaveImage(anhNguoiOnly, fileAnh + "_Nga" + countanhluu.ToString() + ".jpg.jpg");
                                            //kiem tra nguoi giao nhau
                                            string diaChiAPI_KT = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();

                                            var client_KT = new RestSharp.RestClient(diaChiAPI_KT);

                                            client_KT.Timeout = 60000;
                                            var request_KT = new RestSharp.RestRequest
                                            {
                                                Resource = "/NhanDangPoseAI" + index.ToString(),
                                                Method = RestSharp.Method.POST
                                            };

                                            ThongTinRequestPose ttRequet_KT = new ThongTinRequestPose();
                                            ttRequet_KT.fileanhluu = fileAnh + "Nga" + countanhluu.ToString() + ".jpg.jpg";
                                            ttRequet_KT.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(anhNguoiOnly)); // Get Base64
                                                                                                                                 // ttRequet_KT.fileanh = fileAnh + "_Nga" + countanhluu.ToString() + ".jpg.jpg";

                                            //modexuly : 0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam (trên ảnh lớn), 2- phát hiện ngã/nằm sử dụng ảnh người only đã crop
                                            ttRequet_KT.modexuly = 2;
                                            ttRequet_KT.key = MainForm.configs.apiPoseKey;

                                            request_KT.AddJsonBody(ttRequet_KT);
                                            var response_KT = client_KT.Execute(request_KT);

                                            if (response_KT.StatusCode == System.Net.HttpStatusCode.OK)
                                            {
                                                string retStr_KT = response_KT.Content;
                                                if (retStr_KT != "" && retStr_KT.Length > 3)
                                                {
                                                    TraLoiFull_AI_Pose_Nga traLoiFull_AI_AnNinh_KT = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose_Nga>(retStr_KT);
                                                    List<PoseAI_Nga> listNgas = traLoiFull_AI_AnNinh_KT.listPoses;
                                                    if (listNgas != null && listNgas.Count > 0)
                                                    {
                                                        //xoa file trong danh sach cach day 60 giay
                                                        if (listDSCanhBaoNgas[index].Count > 0)
                                                        {
                                                            List<int> listIndexDeletes = new List<int>();
                                                            for (int i = 0; i < listDSCanhBaoNgas[index].Count; i++)
                                                            {
                                                                DSRecAnNinh dsRecAnNinh = listDSCanhBaoNgas[index][i];
                                                                if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBNgaLienTiep) <= DateTime.Now)
                                                                {
                                                                    listIndexDeletes.Add(i);
                                                                }
                                                            }
                                                            if (listIndexDeletes.Count > 0)
                                                            {
                                                                listIndexDeletes.Sort();
                                                                for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                                                                {
                                                                    listDSCanhBaoNgas[index].RemoveAt(listIndexDeletes[i]);
                                                                }
                                                            }
                                                        }

                                                        listFileCoDuLieu_Ngas.TryAdd(anhChupYeuCauNDNga, anhChupYeuCauNDNga);

                                                        List<Rectangle> listRecNgas = new List<Rectangle>();


                                                        listRecNgas.Add(rec);
                                                        Rectangle recNga = rec;
                                                        //luu tam vao du lieu
                                                        XuLyNga(index, countanhluu, ngayGio, recNga, recGioiHan, listRecNgas, traLoiFull_AI_AnNinh_KT, fileAnh, listNgas[0]);

                                                        countanhluu = countanhluu + 1;

                                                    }
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        //List<ChoCopyVideo> listChoCopyFileVideos = new List<ChoCopyVideo>();
        private async Task XuLyNga(int index, int countViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, List<Rectangle> listRecNgas, TraLoiFull_AI_Pose_Nga traLoiFull_AI_AnNinh, string fileAnhGoc, PoseAI_Nga poseChayAI)
        {
            try
            {
                int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                if (recTN_x < 0)
                    recTN_x = 0;
                int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                if (recTN_y < 0)
                    recTN_y = 0;
                int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaKhuonMat> listKQViPhams = new List<KetQuaKhuonMat>();
                bool isXoaTam = false;
                string lyDoBoBienSo = "";
                //xử lý trùng lập toa do                
                if (listDSCanhBaoNgas[index].Count > 0)
                {
                    for (int i = 0; i < listDSCanhBaoNgas[index].Count; i++)
                    {
                        DSRecAnNinh tainanKoBienSo = listDSCanhBaoNgas[index][i];
                        if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                        {
                            lyDoBoBienSo = "recNga trung lap";
                            listDSCanhBaoNgas[index][i].EventDateTime = DateTime.Now;
                            isXoaTam = true;
                            break;
                        }
                    }
                }

                if (!isXoaTam && recGioiHan.Width > 0)
                {
                    if (recGioiHan.Contains(new Point(recCanhBao.X, recCanhBao.Y)) && recGioiHan.Contains(new Point(recCanhBao.X + recCanhBao.Width, recCanhBao.Y + recCanhBao.Height)))
                    {

                    }
                    else
                    {
                        isXoaTam = true;
                        lyDoBoBienSo += "ngoai vung giam sat";
                    }
                }

                if (hieuUngAIs.thuatToanNga == 1 && !isXoaTam)
                {
                    if (poseChayAI.countdoituong > 1)
                    {
                        isXoaTam = true;
                        lyDoBoBienSo += "thuật toán ngã = 1 và Count đối tượng > 1";
                    }
                    else
                    {
                        //kiểm tra theo toa do x_min_max y_min_max
                        if (2 * poseChayAI.min_toado_x < recCanhBao.Width && recCanhBao.Width < 2 * poseChayAI.max_toado_x && 2 * poseChayAI.min_toado_y < recCanhBao.Height && recCanhBao.Height < 2 * poseChayAI.max_toado_y)
                        {
                            //ok
                        }
                        else
                        {
                            isXoaTam = true;
                            lyDoBoBienSo += "lọc theo toa do x_min_max y_min_max";
                        }
                    }
                }

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    tainanKoBienSo.EventDateTime = eventDateTime;
                    tainanKoBienSo.RecAnNinh = recCanhBao;
                    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    //tainanKoBienSo.TenCanhBao = vuKhiChayAI.tennhan;
                    listDSCanhBaoNgas[index].Add(tainanKoBienSo);
                }

                string fileAnhViPham = fileAnhGoc + "Nga" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = new Bitmap(Image.FromFile(fileAnhGoc));
                //Bitmap bmpCropBienSo = configs.CropImage(bmpNew, recCanhBao);
                //if (bmpCropBienSo != null)
                //    configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    //canvas.DrawPolygon(penRed, listPointVungCam.ToArray());
                    canvas.DrawRectangles(penYellow, listRecNgas.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = index;
                viPham.FileAnhGoc = fileAnhGoc;
                viPham.FileAnh = fileAnhViPham;
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "Nga";
                viPham.MaSoDiemGS = ChanelIDCamView100;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                //viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = "Nga";
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecNgas, Formatting.Indented);
                viPham.GocTrai = poseChayAI.goctrai;
                viPham.GocPhai = poseChayAI.gocphai;
                viPham.GocGioiHan = poseChayAI.gocgioihan;

                //lưu SQL
                string tenBang = "tblEventNga_" + viPham.EventDateTime.ToString("yyyy_MM");
                string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, GocTrai, GocPhai, GocGioiHan, ViTri, KinhDo, ViDo) values ('" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', " + viPham.GocTrai + ", " + viPham.GocPhai + ", " + viPham.GocGioiHan + ", N'" + tenCameras + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";
                object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                Int64 idEvent = 0;
                if (ob != null)
                {
                    idEvent = Int64.Parse(ob.ToString());

                    //luu thong tin vao bang temp
                    string commandTemp = "insert into tblEventTempNga (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, GocTrai, GocPhai, GocGioiHan, ViTri, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', " + viPham.GocTrai + ", " + viPham.GocPhai + ", " + viPham.GocGioiHan + ", N'" + tenCameras + "', '" + hieuUngAIs.kinhDo + "', '" + hieuUngAIs.viDo + "')";

                    MainForm.configs.ExecuteCommand(commandTemp);

                    //ghi hình
                    Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, viPham.FileAnh + ".mp4"));

                    if (idEvent > 0 && !isXoaTam)
                    {

                        #region đẩy dữ liệu về máy chủ quản lý tập trung
                        //if (Configuration.IPMayChu != "")
                        //{
                        //    isKhongDayVideoVeServers[index] = false;

                        //    DayDuLieuVeTrungTam ttRequet = new DayDuLieuVeTrungTam();
                        //    //string tenBang = "tblEventRL_" + ngayGio.Year.ToString() + "_" + ngayGio.Month.ToString();
                        //    //commandString = commandString.Replace("tblEvent", tenBang);
                        //    ttRequet.commandMaHoa = CryptorEngine.Encrypt(commandString, true);
                        //    ttRequet.vehicleImagePath = vehicleImagePath;
                        //    Task.Run(() => configs.InsertCommandTrungTam(ttRequet, hieuUngAIs.maSoDiemGS));
                        //}
                        #endregion

                        KetQuaObjectAI kqNga = new KetQuaObjectAI();
                        kqNga.IndexCam = currentCamera.ID;
                        kqNga.TenCam = tenCameras;//currentCamera.TextOverlay;
                        kqNga.MaSoDiemGS = ChanelIDCamView100;
                        kqNga.KinhDo = hieuUngAIs.kinhDo;
                        kqNga.ViDo = hieuUngAIs.viDo;
                        kqNga.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqNga.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqNga.IsDoiChieuOK = false;
                        //kqKhuonMat.recCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqNga.LoaiBaoCao = "nga";
                        kqNga.TenDoiTuong = "";
                        kqNga.FileAnhTrungKhop = "";
                        kqNga.FileAnh = fileAnhViPham;
                        if (MainForm.configs.isSendBuffer && File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqNga.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");

                        }
                        kqNga.PathImageAIObj = fileAnhViPham + ".jpg";
                        kqNga.PathImageToanCanh = fileAnhGoc;
                        kqNga.PathImageToanCanhVeHinh = fileAnhViPham;
                        kqNga.LoiViPham = "nga";
                        kqNga.IdEvent = idEvent;

                        if (NhanDangNgaCompleteEvent != null)
                        {
                            NhanDangNgaCompleteEvent(this, kqNga);
                        }

                        #region đẩy dữ liệu về máy chủ FTP
                        if (allowSyncImageToServer)
                        {
                            List<string> listFtpFiles = new List<string>();
                            if (!string.IsNullOrEmpty(kqNga.PathImageAIObj) && File.Exists(kqNga.PathImageAIObj))
                                listFtpFiles.Add(kqNga.PathImageAIObj);
                            if (!string.IsNullOrEmpty(kqNga.PathImageToanCanh) && File.Exists(kqNga.PathImageToanCanh))
                                listFtpFiles.Add(kqNga.PathImageToanCanh);
                            if (!string.IsNullOrEmpty(kqNga.PathImageToanCanhVeHinh) && File.Exists(kqNga.PathImageToanCanhVeHinh))
                                listFtpFiles.Add(kqNga.PathImageToanCanhVeHinh);

                            listFileToUpload.Enqueue(new FileUploadItem(listFtpFiles));
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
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
                        hieuUngAIs = JsonConvert.DeserializeObject<HieuUngAI>(currentCamera.GPS);
                        selected_ai = get_selected_ai_description(hieuUngAIs);
                        labelCameraName.Text = currentCamera.Name + " [" + selected_ai + "]";

                        if (currentCamera.CaptureMode == 0)
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkGreen);
                        else if (currentCamera.CaptureMode == 1)
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkBlue);
                        else if (currentCamera.CaptureMode == 2 || currentCamera.CaptureMode == 3)
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.DarkOrange);
                        else
                            labelCameraName.SafeInvoke(d => d.ForeColor = Color.Red);

                        labelDetectionTime1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);
                        lblMotionLevel1.SafeInvoke(d => d.Visible = currentCamera.CaptureMode == 1);

                        StartAnalyze();
                    }

                    panelCamera.Controls.Clear();

                    if (!MainForm.configs.khongHienThiVideo)
                    {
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
        //FTPService ftpService = null;
        private void SaveFtpTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (listFileToUpload.Count > 0 && !prepareToStop && !StaticPool.prepareToRestartOrShutdown)
                {
                    labelCameraName.SafeInvoke(d => d.Text = currentCamera.Name + " [" + selected_ai + " S:" + listFileToUpload.Count + "]");
                    if (!syncImageWorker1.IsBusy)
                    {
                        syncImageWorker1.RunWorkerAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SaveFtpTimer_Tick: " + ex);
            }
            
        }

        FileUploader fileUploader = new FileUploader(Configuration.ipSyncImageServer, Configuration.portSyncImage, Configuration.tokenSyncImage);

        private void AddErrorFileToES(string errorFile)
        {
            try
            {
                string tenBang = "tblerrorfile";
                if (!MainForm.configs.clientES.Indices.Exists(tenBang).Exists)
                {
                    MainForm.configs.clientES.Indices.Create(tenBang, c => c
                         .Map<ErrorFile>(m => m.AutoMap())
                     );
                }

                ErrorFile errorFile1 = new ErrorFile();
                errorFile1.EventDateTime = DateTime.Now;
                errorFile1.file = errorFile;
                errorFile1.camid = CurrentCamera.ID;

                var response = MainForm.configs.clientES.IndexAsync(errorFile1, idx => idx.Index(tenBang));
                Console.WriteLine("Luu file sync loi vao Elastic : " + errorFile + "--- Response:" + response.Result.ToString());
                StaticPool.SaveToLogFile_Debug("Luu file sync loi vao Elastic : " + errorFile + "--- Response:" + response.Result.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddErrorFileToES: " + ex);
                StaticPool.SaveToLogFile_Debug("AddErrorFileToES: " + ex);
            }
        }

        private void syncImageWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    if (listFileToUpload.TryPeek(out var item))
                    {
                        //if ((DateTime.Now - item.AddedTime).TotalSeconds >= 5)
                        {
                            if (listFileToUpload.TryDequeue(out var files))
                            {
                                ///Đẩy qua FTP
                                //await ftpService.UploadFilesAsync(files.Files);

                                ///Đẩy qua restapi
                                foreach (var file in files.Files)
                                {
                                    //Stopwatch sw = Stopwatch.StartNew();
                                    if (!fileUploader.UploadFilePro(file, file))
                                    {
                                        AddErrorFileToES(file);
                                    }
                                    //sw.Stop();
                                    //Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");
                                }

                                ///Đẩy qua restapi by task
                                //await Task.WhenAll(files.Files.Select(file => Task.Run(() =>
                                //{
                                //    if (!fileUploader.UploadFile(file))
                                //    {
                                //        AddErrorFileToES(file);
                                //    }
                                //})));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("syncImageWorker1_DoWork: " + ex);
            }
        }

        #region xử lý sự kiến Tạo ra từ AIFace_Tracking
        private void OnCreated1(object sender, FileSystemEventArgs e)
        {
            try
            {
                //if (isBatDauPhanTichSauKhiPhanMemKhoiDong)
                {
                    string value = e.FullPath;
                    //Configuration.logger.Information(e.Name);
                    //if (!value.Contains("jpg.jpg") && !value.Contains("VeHinh.jpg"))
                    //0000032822.json
                    if (e.Name.Length == 15)
                    {
                        //listFileAnh1.Enqueue(value);
                        Task.Run(() => DuaVaoHangDoiXuLy(value + "2"));
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Oncreated 1 " + ex.ToString());
            }

        }

        private ConcurrentQueue<string> listXuLy1s = new ConcurrentQueue<string>();
        private void DuaVaoHangDoiXuLy(string fileAnhGocSnap)
        {
            try
            {
                listXuLy1s.Enqueue(File.ReadAllText(fileAnhGocSnap));
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("DuaVaoHangDoiXuLy " + ex.ToString());
            }
        }

        private void timerXuLy_Tick(object sender, EventArgs e)
        {
            try
            {
                if (listXuLy1s.Count > 0 && !XuLyWorker.IsBusy)
                {
                    XuLyWorker.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Timer xu ly " + ex.ToString());
            }
        }

        private void XuLyWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //day lai du lieu
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    if (listXuLy1s.Count > 0 && listXuLy1s.TryDequeue(out string datastring))
                    {
                        //Configuration.logger.Information(datastring);
                        List<ObjectResponseAIFace> objResponseAIFace = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(datastring);
                        LuuThongTinKM_AIPython(objResponseAIFace);
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void LuuThongTinKM_AIPython(List<ObjectResponseAIFace> objResponseAIFace)
        {
            try
            {
                List<KetQuaObjectAI> listKQKhuonMats = new List<KetQuaObjectAI>();
                #region Xử lý Response      
                if (objResponseAIFace.Count > 0)
                {
                    #region Get face result để tạo ra chuổi JSON
                    List<Rectangle> listRecs = new List<Rectangle>();
                    List<ObjectChiTietJson> listChiTietJson = new List<ObjectChiTietJson>();
                    string pathAnhGoc = "";
                    for (int i = 0; i < objResponseAIFace.Count; i++)
                    {
                        if (StaticPool.prepareToRestartOrShutdown)
                            break;

                        ObjectChiTietJson objectChiTietJson = new ObjectChiTietJson();
                        objectChiTietJson.facex = objResponseAIFace[i].x;
                        objectChiTietJson.facey = objResponseAIFace[i].y;
                        objectChiTietJson.facew = objResponseAIFace[i].w;
                        objectChiTietJson.faceh = objResponseAIFace[i].h;
                        objectChiTietJson.scoreDetect = objResponseAIFace[i].detection_score;
                        objectChiTietJson.gioitinh = objResponseAIFace[i].sex;
                        objectChiTietJson.tuoi = objResponseAIFace[i].age;
                        if (pathAnhGoc == "")
                        {
                            pathAnhGoc = Regex.Replace(objResponseAIFace[i].face_img_path, @"\d+\.jpg$", "", RegexOptions.IgnoreCase);
                        }
                        if (objResponseAIFace[i].identificationResults.Count > 0)
                        {
                            IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                            Int64 face_id = -1;
                            Int64.TryParse(identificationResult.face_id, out face_id);

                            objectChiTietJson.idNhanVien = face_id;
                            objectChiTietJson.tenNhanvien = identificationResult.face_name;
                            objectChiTietJson.scoreDoiChieu = identificationResult.recognition_score;
                        }

                        Rectangle rec = new Rectangle(objResponseAIFace[i].x, objResponseAIFace[i].y, objResponseAIFace[i].w, objResponseAIFace[i].h);
                        listRecs.Add(rec);
                        listChiTietJson.Add(objectChiTietJson);
                    }

                    // Convert các list ra chuỗi Json
                    string listRecSQL = "";
                    string ChiTietJsonLuuSQL = "";

                    if (listRecs.Count > 0)
                    {
                        listRecSQL = JsonConvert.SerializeObject(listRecs, Formatting.Indented);
                    }
                    if (listChiTietJson.Count > 0)
                    {
                        ChiTietJsonLuuSQL = JsonConvert.SerializeObject(listChiTietJson, Formatting.Indented);
                    }

                    #endregion


                    string pathAnhVeHinh = pathAnhGoc + string.Format(".VeHinhKM.jpg");

                    if (!StaticPool.prepareToRestartOrShutdown)
                    {
                        #region Đối chiếu với danh sách đối tượng và lưu vào CSDL
                        for (int i = 0; i < objResponseAIFace.Count; i++)
                        {
                            #region Lấy các thông tin để lưu vào CSDL & đồng thời đối chiếu với danh sách đối tượng

                            int x_ = (objResponseAIFace[i].x);
                            int y_ = (objResponseAIFace[i].y);
                            int w_ = (objResponseAIFace[i].w);
                            int h_ = (objResponseAIFace[i].h);
                            string fileAnhKM = objResponseAIFace[i].face_img_path + "KM.jpg";
                            double scoreDetectFace = objResponseAIFace[i].detection_score;
                            double scoreNhanDang = 0;
                            string gioitinh = objResponseAIFace[i].sex;
                            int tuoi = objResponseAIFace[i].age;
                            bool isMatTrucDien = false;
                            bool isTiepTuc = true;

                            //lưu vào SQL 
                            bool isDoiChieuThanhCong = false;
                            double diemDoiChieu = 0;

                            Int64 idNhanVien = -1;
                            string tenNhanVien = "";
                            string diaChi = "";
                            string masoNhanVien = "";
                            string phongBan = "";
                            string chucVu = "";
                            string fileAnhKhuonMatChinh = "";
                            string fileAnhTrungKhop = "";

                            bool isSuKienLienKet = false;
                            bool isNhanVienBiKhoa = false;
                            bool isMoCua = false;
                            string maKhongMoCua = "";
                            bool isGiaMao = false;

                            string namSinh = "";
                            string bietDanh = "";
                            string vuViec = "";
                            string donViCanCanhBao = "";

                            string tenNhom_NhanVien = "";

                            if (objResponseAIFace[i].identificationResults.Count > 0)
                            {
                                // Kết quả đối chiếu
                                IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                                Int64.TryParse(identificationResult.face_id, out idNhanVien);

                                if (idNhanVien > -1)
                                {
                                    NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
                                    // Trường hợp khuôn mặt có trong danh sách đối tượng
                                    if (nhanVien != null)
                                    {
                                        isDoiChieuThanhCong = true;
                                        diemDoiChieu = identificationResult.recognition_score;
                                        scoreNhanDang = identificationResult.recognition_score;
                                        fileAnhTrungKhop = identificationResult.reg_img_path;
                                        tenNhom_NhanVien = nhanVien.Nhom;
                                        isNhanVienBiKhoa = nhanVien.IsKhoaNhanVien;
                                        tenNhanVien = nhanVien.HoTen;
                                        diaChi = nhanVien.DiaChi;
                                        masoNhanVien = nhanVien.MaSoNhanVien;
                                        phongBan = nhanVien.PhongBan;
                                        chucVu = nhanVien.ChucVu;
                                        fileAnhKhuonMatChinh = nhanVien.FileAnhKhuonMatChinh;
                                        namSinh = nhanVien.NamSinh;
                                        bietDanh = nhanVien.BietDanh;
                                        vuViec = nhanVien.VuViec;
                                        donViCanCanhBao = nhanVien.DonViCanCanhBao;
                                    }
                                    // Trường hợp khuôn mặt có trong danh sách đối tượng
                                    else
                                    {
                                        idNhanVien = -1;
                                        isDoiChieuThanhCong = false;
                                    }
                                }
                            }

                            string ghiChuSQL = "";

                            double diemSoHienThi = 0;
                            if (scoreNhanDang > 0)
                            {
                                diemSoHienThi = (double)((scoreNhanDang * 100 - MainForm.configs.ptdt_b) / MainForm.configs.ptdt_a);
                                if (diemSoHienThi > 99)
                                    diemSoHienThi = 99;
                            }

                            int gateID = currentCamera.GateID;
                            int cameraID = currentCamera.ID;
                            string kinhDo = KinhDo.ToString();
                            string viDo = ViDo.ToString();
                            string ipMayXuLy = MainForm.configs.ipMayTinh;

                            #endregion

                            AnhChupNhanDang anhChupYeuCauNDKM = new AnhChupNhanDang();
                            anhChupYeuCauNDKM.pathAnhChup = pathAnhGoc;
                            anhChupYeuCauNDKM.ngayGio = MainForm.configs.LayNgayGioTuDuongDanAnh(pathAnhGoc);
                            anhChupYeuCauNDKM.CamID = currentCamera.ID;
                            anhChupYeuCauNDKM.CameraidTruyenveView100 = currentCamera.GateID;

                            string tencam = tenCameras;
                            string diaDiem = currentCamera.LaneLocation;
                            double scorelimit = MainForm.configs.diemDoiChieuGH;
                            int nguongChonTrackbarDoiChieu = MainForm.configs.nguongChonTrackbarDoiChieu;
                            //Nếu có giới hạn theo camera thì tính điểm theo giới hạn thì tính toán lại socrelimit
                            if (hieuUngAIs.nguongChonTrackbarDoiChieu > 0)
                            {
                                nguongChonTrackbarDoiChieu = hieuUngAIs.nguongChonTrackbarDoiChieu;
                                scorelimit = (nguongChonTrackbarDoiChieu * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
                            }

                            #region lưu vào CSDL SQLServer
                            string tenBangEvent = "tblEvent_" + anhChupYeuCauNDKM.ngayGio.ToString("yyyy_MM");
                            string commandString = "insert into " + tenBangEvent + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, FaceRecX, FaceRecY, FaceRecWidth, FaceRecHeight, GioiTinh, Tuoi, ListRec, IsDoiChieuThanhCong, IDNhanVien, TenNhanVien, DiaChi, MaSoNhanVien, PhongBan, ChucVu, FileAnhKhuonMatChinh, FileAnhTrungKhop, GhiChu, DiemDoiChieu, DiemDoiChieuHienThi, DiemDoiChieuGH, NguongChonTrackbarDoiChieu, ScoreNhoNhatSetting, ScoreLonNhatSetting, isSuKienLienKet, IsKhoaNhanVien, IsMoCua, MaKhongMoCua, ConfidenceDetect, ChiTietJson, TenCam, NamSinh, BietDanh, VuViec, DonViCanCanhBao, IsMatTrucDien, GateID, LaneLocation, CameraID, IPMayXuLy, KinhDo, ViDo) values ('"
                                    + anhChupYeuCauNDKM.ngayGio + "', " + currentCamera.ID + ", N'" + anhChupYeuCauNDKM.pathAnhChup + "', N'" + fileAnhKM + "', " + x_ + ", " + y_ + ", " + w_ + ", " + h_ + ", '" + gioitinh + "', " + tuoi + ", N'" + listRecSQL + "', '" + isDoiChieuThanhCong + "', " + idNhanVien + ", N'" + tenNhanVien + "', N'" + diaChi + "', N'" + masoNhanVien + "', N'" + phongBan + "', N'" + chucVu + "', N'" + fileAnhKhuonMatChinh + "', N'" + fileAnhTrungKhop + "', N'" + ghiChuSQL + "', " + scoreNhanDang + ", " + diemSoHienThi + ", " + scorelimit + ", " + nguongChonTrackbarDoiChieu + ", " + MainForm.configs.nguongScoreThapNhat + ", " + MainForm.configs.nguongScoreCaoNhat + ", '" + isSuKienLienKet + "', '" + isNhanVienBiKhoa + "', '" + isMoCua + "', '" + maKhongMoCua + "', " + scoreDetectFace + ", N'" + ChiTietJsonLuuSQL + "', N'" + tencam + "', N'" + namSinh + "', N'" + bietDanh + "', N'" + vuViec + "', N'" + donViCanCanhBao + "', '" + isMatTrucDien + "', " + gateID + ", N'" + diaDiem + "', " + cameraID + ", '" + ipMayXuLy + "', '" + kinhDo + "', '" + viDo + "')";

                            object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");
                            if (ob != null)
                            {
                                Int64 idEvent = Int64.Parse(ob.ToString());

                                #region kiểm tra xem có cần nhận dạng thêm cảm xúc, khẩu trang, kính, râu ria

                                int modeXuLy = -1;//0-ca hai, 1-emotion, 2-khautrang, kinh, rauria

                                if (MainForm.configs.isFaceEmotion && MainForm.configs.isFaceKhauTrangKinhRau)
                                {
                                    modeXuLy = 0;
                                }
                                else if (MainForm.configs.isFaceEmotion)
                                {
                                    modeXuLy = 1;
                                }
                                else if (MainForm.configs.isFaceKhauTrangKinhRau)
                                {
                                    modeXuLy = 2;
                                }
                                #endregion

                                #region Thêm khuôn mặt nhận dạng được vào List kết quả
                                KetQuaObjectAI kqKhuonMat = new KetQuaObjectAI();
                                kqKhuonMat.IndexCam = currentCamera.ID;
                                kqKhuonMat.TenCam = tenCameras;//MainForm.configs.cameras[kmtd.index-1].TextOverlay;// Trừ 1 vì bắt đầu từ cam[0] nhưng textOverlay bắt đầu từ Cam1
                                kqKhuonMat.MaSoDiemGS = ChanelIDCamView100;


                                kqKhuonMat.EventDateTime = anhChupYeuCauNDKM.ngayGio;
                                kqKhuonMat.IsDoiChieuOK = isDoiChieuThanhCong;
                                kqKhuonMat.IdEvent = idEvent;
                                kqKhuonMat.LoaiBaoCao = "khuon_mat";
                                kqKhuonMat.TenDoiTuong = tenNhanVien;

                                kqKhuonMat.PhongBan = phongBan;
                                kqKhuonMat.ChucVu = chucVu;

                                kqKhuonMat.NamSinh = namSinh;
                                kqKhuonMat.VuViec = vuViec;
                                kqKhuonMat.BietDanh = bietDanh;
                                kqKhuonMat.DoViCanCanhBao = donViCanCanhBao;
                                kqKhuonMat.DiaChi = diaChi;
                                kqKhuonMat.Nhom = "";
                                kqKhuonMat.GhiChu = ghiChuSQL;

                                kqKhuonMat.FileAnhTrungKhop = fileAnhTrungKhop;
                                kqKhuonMat.FileAnh = fileAnhKM;

                                kqKhuonMat.PathImageAIObj = fileAnhKM;
                                if (File.Exists(fileAnhKM))
                                {
                                    kqKhuonMat.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhKM);
                                }

                                kqKhuonMat.PathImageToanCanh = pathAnhGoc;
                                kqKhuonMat.PathImageToanCanhVeHinh = pathAnhVeHinh;
                                //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                                kqKhuonMat.PathAIDacTinhKM = fileAnhKM.Replace("KM.jpg", "DacDiemAI");

                                kqKhuonMat.IdDoiTuong = idNhanVien;
                                //kqKhuonMat.dacdiemKM = kmtd.listDacDiemKM[i];

                                kqKhuonMat.FaceRecX = x_;
                                kqKhuonMat.FaceRecY = y_;
                                kqKhuonMat.FaceRecWidth = w_;
                                kqKhuonMat.FaceRecHeight = h_;
                                kqKhuonMat.ListFaceRecs = listRecSQL;

                                kqKhuonMat.IsMoCua = isMoCua;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm

                                kqKhuonMat.DiemDoiChieuHienThi = diemSoHienThi;
                                kqKhuonMat.NguongChonTrackbarDoiChieu = nguongChonTrackbarDoiChieu;

                                kqKhuonMat.RecBienSo = new Rectangle(x_, y_, w_, h_);

                                kqKhuonMat.KinhDo = KinhDo.ToString();
                                kqKhuonMat.ViDo = ViDo.ToString();
                                kqKhuonMat.IpMayXuLy = MainForm.configs.ipMayTinh.ToString();
                                kqKhuonMat.CaptureMode = currentCamera.CaptureMode;
                                kqKhuonMat.TrackID = objResponseAIFace[i].track_id;
                                kqKhuonMat.BestFace_score = objResponseAIFace[i].bestFace_score;
                                if (modeXuLy >= 0)
                                {
                                    Task.Run(() => NhanDangEmotionKT_Kinh(tenBangEvent, idEvent, modeXuLy, fileAnhKM, kqKhuonMat));
                                }

                                listKQKhuonMats.Add(kqKhuonMat);
                                #endregion
                            }
                            #endregion

                        }
                        #endregion

                        ///**/
                        LuuAnhTCVeHinhKM(pathAnhGoc, pathAnhVeHinh, listKQKhuonMats);
                    }
                }
                #endregion

                #region Nếu list kết quả khuôn mặt có giá trị thì tạo Event để đẩy ra MainForm
                if (listKQKhuonMats.Count > 0 && NhanDangKMCompleteEvent != null)
                {
                    NhanDangKMCompleteEvent(this, listKQKhuonMats);
                }
                #endregion

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        private async void lnkDangKyXe_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser != null && currentCamera != null)
                {
                    string bienSo = "";
                    //Chụp ảnh -> Trả về biển số đầu tiên
                    if (currentCamera.FPS >= 1)
                    {
                        await Task.Run(() =>
                        {
                            string imageFolder = MainForm.configs.CreateImageFolder("Cam" + currentCamera.ID);
                            string anhGoc = imageFolder + "\\" + DateTime.Now.ToString("HHmmss_fff") + "_Cam" + currentCamera.ID.ToString() + "_View100ID_" + currentCamera.Chanel.ToString() + "_" + hieuUngAIs.maSoDiemGS.ToString() + "_" + hieuUngAIs.maSoHuongGS.ToString() + "BBAI.jpg";

                            bool checkLuuAnhGoc = false;
                            if (currentCamera.FPS >= 1)
                                checkLuuAnhGoc = currentCamera.SaveCurrentVideoFrame(anhGoc);

                            if (checkLuuAnhGoc)
                            {
                                if (!string.IsNullOrEmpty(anhGoc))
                                {
                                    bienSo = MainForm.configs.GetPlateNumberFromFile(anhGoc);
                                }
                            }
                        });
                        if (!string.IsNullOrEmpty(bienSo))
                        {
                            frmChiTietXeCB f = new frmChiTietXeCB();
                            f.PlateNumber = bienSo;
                            if (f.ShowDialog() == DialogResult.OK)
                            {
                                MainForm.configs.LoadVehicle();
                            }
                        }    
                            
                    }
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnImageSetting_Click(null, null);
        }
    }
}
