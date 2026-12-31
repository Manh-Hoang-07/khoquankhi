using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Runtime.InteropServices;
using System.Threading;
using STM_AnNinh.Cameras;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Forms.Records.Sites;
using STM_AnNinh.Cameras.Support;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Setup.Devices
{
    public partial class frmImageSetting : Form
    {
        public int indexCam = -1;
        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }

        private bool stopcameraOnClosing = true;
        private bool? fastRenderingCu;  // ô ở danh sách bật vẽ nhanh; form này hình lớn nên vẽ đủ chất lượng, đóng form thì trả lại
        public bool StopCameraOnClosing
        {
            set { stopcameraOnClosing = value; }
        }

        public bool EnablePlateLocationSetting
        {
            set 
            {
                linkLabel1.Visible = value;
            }
        }

        // Người (PAR): hàng + tab đã khai trong Designer (frmImageSetting.Designer.cs/.resx),
        // chỉ giữ trạng thái vùng vẽ tạm ở logic.
        private List<Point_xy> parRegionPoints = new List<Point_xy>();

        public frmImageSetting()
        {
            InitializeComponent();

            string[] colorNames = System.Enum.GetNames(typeof(KnownColor));
            cbxFontColor.Items.AddRange(colorNames);
            TaoControlSigLIP();
        }

        // Xác nhận lại khói cháy bằng SigLIP: tạo bằng code (không sửa .resx), đặt dưới thanh ngưỡng khói
        CheckBox chkFireSigLIP;
        Label lblFireSigLIPScore, lblFireSigLIPScoreValue;
        TrackBar trkFireSigLIPScore;

        void TaoControlSigLIP()
        {
            bool en = StaticPool.language == "en-US";
            int y = trkSmokeMinConfidence.Bottom + 4;
            chkFireSigLIP = new CheckBox
            {
                Name = "chkFireSigLIP", AutoSize = false, Location = new Point(chkFireRecheck.Left, y), Size = new Size(400, 22),
                Font = chkFireRecheck.Font, ForeColor = chkFireRecheck.ForeColor,
                Text = en ? "Re-verify fire/smoke with SigLIP server" : "Xác nhận lại khói cháy bằng máy chủ SigLIP",
            };
            lblFireSigLIPScore = new Label
            {
                Name = "lblFireSigLIPScore", AutoSize = false, Location = new Point(lblSmokeMinConfidence.Left, y + 28), Size = lblSmokeMinConfidence.Size,
                Font = lblSmokeMinConfidence.Font, ForeColor = lblSmokeMinConfidence.ForeColor,
                Text = en ? "Minimum SigLIP score" : "Điểm SigLIP tối thiểu",
            };
            lblFireSigLIPScoreValue = new Label
            {
                Name = "lblFireSigLIPScoreValue", AutoSize = false, Location = new Point(lblSmokeMinConfidenceValue.Left, y + 28), Size = lblSmokeMinConfidenceValue.Size,
                Font = lblSmokeMinConfidenceValue.Font, ForeColor = Color.Red, Text = "50%",
            };
            trkFireSigLIPScore = new TrackBar
            {
                Name = "trkFireSigLIPScore", Location = new Point(trkSmokeMinConfidence.Left, y + 45), Size = trkSmokeMinConfidence.Size,
                Minimum = 0, Maximum = 100, TickFrequency = 5, Value = 50,
            };
            chkFireSigLIP.CheckedChanged += (s, e) =>
            {
                lblFireSigLIPScore.Enabled = trkFireSigLIPScore.Enabled = lblFireSigLIPScoreValue.Enabled = chkFireSigLIP.Checked;
                btnSaveImageSetting.Enabled = true;
            };
            trkFireSigLIPScore.ValueChanged += (s, e) =>
            {
                lblFireSigLIPScoreValue.Text = trkFireSigLIPScore.Value == 0 ? (en ? "server" : "mặc định") : trkFireSigLIPScore.Value + "%";
                btnSaveImageSetting.Enabled = true;
            };
            panelFireConfig.Controls.AddRange(new Control[] { chkFireSigLIP, lblFireSigLIPScore, lblFireSigLIPScoreValue, trkFireSigLIPScore });
            panelFireConfig.Height = Math.Max(panelFireConfig.Height, trkFireSigLIPScore.Bottom + 4);
            tabFire.AutoScroll = true;      // tab thấp hơn khung cài đặt thì cuộn được
            new ToolTip().SetToolTip(chkFireSigLIP, en
                ? "Rejected detections are still saved but marked as temporarily deleted and no alert is raised. If the server is down, alerts are raised as usual."
                : "Không đạt thì vẫn lưu sự kiện nhưng đánh dấu xóa tạm, không bật cảnh báo. Máy chủ SigLIP lỗi thì vẫn cảnh báo như cũ.");
        }
        DiemGS diemGS_current = new DiemGS();

        // giá trị lưu ứng với từng dòng của cboStorageFolder; "" là theo thư mục mặc định
        readonly List<string> storageChoices = new List<string>();

        void LoadStorageFolderChoices(string selected)
        {
            bool en = StaticPool.language == "en-US";
            var folders = STM_AnNinh.Core.Storage.StorageFolders.All();
            storageChoices.Clear();
            cboStorageFolder.Items.Clear();

            storageChoices.Add("");
            cboStorageFolder.Items.Add((en ? "Default" : "Mặc định") + " (" + STM_AnNinh.Core.Storage.StorageFolders.Normalize(folders[0]) + ")");
            int index = selected == "" || STM_AnNinh.Core.Storage.StorageFolders.Same(selected, folders[0]) ? 0 : -1;
            foreach (string folder in folders.Skip(1))
            {
                if (index < 0 && STM_AnNinh.Core.Storage.StorageFolders.Same(folder, selected)) index = storageChoices.Count;
                storageChoices.Add(folder);
                cboStorageFolder.Items.Add(STM_AnNinh.Core.Storage.StorageFolders.Normalize(folder));
            }
            if (index < 0)
            {
                index = storageChoices.Count;
                storageChoices.Add(selected);
                cboStorageFolder.Items.Add(selected + (en ? " (not in the list, saving to default)" : " (không có trong danh sách, đang lưu vào mặc định)"));
            }
            cboStorageFolder.SelectedIndex = index;
        }
        HieuUngAI hieuUngAI_current = new HieuUngAI();
        /// <summary>Hiện tab "Ghi video" khi camera có ít nhất một chức năng cảnh báo AI được bật, ẩn khi không.
        /// Ngoại lệ: camera qua web (Panasonic/PanasonicPro/IPRO, cổng khác 554) thì luôn hiện tab này,
        /// vì checkbox ghi video nằm trong groupBox8 của tab, không phụ thuộc chức năng cảnh báo.</summary>
        void CapNhatTabGhiVideo()
        {
            bool coAI = chkVungCam.Checked || chkDamDong.Checked || chkVuKhi.Checked || chkDanhNhau.Checked
                     || chkRoiViTri.Checked || chkNga.Checked || chkChay.Checked || chkCameraBiChe.Checked
                     || KhoiDongCamera.CoTheQuaWeb(currentCamera);
            bool dangHien = tabControl1.TabPages.Contains(tabPage3);
            if (coAI && !dangHien) tabControl1.TabPages.Add(tabPage3);
            else if (!coAI && dangHien) tabControl1.TabPages.Remove(tabPage3);
        }

        /// <summary>Điền "Link ghi hình" từ nguồn camera: rtsp thì chèn tài khoản, file thì lấy đường dẫn, còn lại tạo mẫu rtsp theo IP.</summary>
        private void btnGoiYLinkGhiHinh_Click(object sender, EventArgs e)
        {
            if (currentCamera == null) return;
            string link = GoiYLinkGhiHinh(currentCamera);
            if (!string.IsNullOrWhiteSpace(txtLinkGhiHinh.Text) && txtLinkGhiHinh.Text.Trim() != link
                && MessageBox.Show(this, "Thay link hiện tại bằng:\r\n" + AnMatKhau(link), "Gợi ý link ghi hình",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            txtLinkGhiHinh.Text = link;
            txtLinkGhiHinh.Focus();
            // mẫu chưa có đường dẫn của hãng: chọn phần "/..." để người dùng gõ đè
            int i = link.IndexOf("/...", StringComparison.Ordinal);
            if (i >= 0) txtLinkGhiHinh.Select(i + 1, 3);
            else txtLinkGhiHinh.SelectionStart = link.Length;
        }

        private static string GoiYLinkGhiHinh(Camera cam)
        {
            string src = (cam.VideoSource ?? "").Trim().Trim('"');
            if (cam.CameraType == CameraType.VideoFile || (src.Length > 0 && System.IO.File.Exists(src)))
                return src;

            string user = cam.Login ?? "", pass = cam.Password ?? "";
            string taiKhoan = user.Length == 0 ? "" : Uri.EscapeDataString(user) + (pass.Length > 0 ? ":" + Uri.EscapeDataString(pass) : "") + "@";

            Uri uri;
            if (Uri.TryCreate(src, UriKind.Absolute, out uri) && !uri.IsFile)
            {
                if (uri.Scheme.Equals("rtsp", StringComparison.OrdinalIgnoreCase))
                {
                    // nguồn đã là rtsp: dùng luôn, thêm tài khoản nếu link chưa có
                    if (uri.UserInfo.Length > 0 || taiKhoan.Length == 0) return src;
                    return "rtsp://" + taiKhoan + src.Substring("rtsp://".Length);
                }
                return "rtsp://" + taiKhoan + uri.Host + ":554/...";
            }

            // nguồn chỉ là IP / tên máy
            if (src.Length > 0 && src.IndexOfAny(new[] { '/', '\\', ' ' }) < 0)
                return "rtsp://" + taiKhoan + src.Split(':')[0] + ":554/...";
            return "rtsp://" + (taiKhoan.Length > 0 ? taiKhoan : "admin:matkhau@") + "192.168.1.64:554/...";
        }

        private static string AnMatKhau(string link)
        {
            return System.Text.RegularExpressions.Regex.Replace(link, @"^(\w+://[^:/@]*:)[^@/]*@", "$1****@");
        }

        private bool daNapQuaWeb = false;

        // Tích/bỏ tích "lấy luồng qua web" phải thấy ngay trên preview: ngắt phiên chuyển tiếp trước,
        // rồi khởi động lại bằng đúng giá trị vừa tích (chưa bấm Lưu nên không đọc lại GPS).
        // Chỉ có tác dụng khi form tự khởi động camera (StopCameraOnClosing = true); khi mở từ ô camera
        // (StopCameraOnClosing = false) luồng đang chạy ở lưới, đổi ở lần khởi động camera tiếp theo.
        private void KhoiDongLaiPreviewQuaWeb()
        {
            if (!daNapQuaWeb || !stopcameraOnClosing || currentCamera == null || currentCamera.videoSourcePlayer == null)
                return;
            try
            {
                KhoiDongCamera.ChuanBiNgat(currentCamera);
                currentCamera.SignalToStop();
                currentCamera.Stop();
                KhoiDongCamera.Chay(currentCamera, chkQuaWeb.Enabled && chkQuaWeb.Checked);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Cài đặt ảnh - khởi động lại preview khi đổi qua web lỗi", ex);
            }
        }

        private static string PARBoundingBoxTuPolygon(List<Point_xy> pts)
        {
            if (pts == null || pts.Count == 0) return "";
            int x = pts.Min(q => q.x), y = pts.Min(q => q.y);
            int w = pts.Max(q => q.x) - x, h = pts.Max(q => q.y) - y;
            return x + ";" + y + ";" + w + ";" + h;
        }

        private void frmImageSetting_Load(object sender, EventArgs e)
        {
            string loiCamera = null;
            try
            {
                // Tab 3 (ghi video): vị trí / ẩn-hiện của groupBox8 và các ô ID
                // View100 đã đưa về Designer/resx nên Designer hiển thị đúng bố cục lúc chạy.
                // Ở đây chỉ đổi tiêu đề theo ngôn ngữ.
                // Camera bị che: bật ô theo cờ phần mềm (resx không khóa nữa, nhưng bản cũ vẫn khóa)
                chkCameraBiChe.Enabled = StaticPool.isCoCamChe;

                bool en = StaticPool.language == "en-US";
                tabPage3.Text = en ? "Other parameters" : "Thông số khác";
                hdr_groupBox8.Text = en ? "Alert video clip" : "Video đoạn cảnh báo";
                chkGhiVideo.Text = en ? "Record video when an event is detected" : "Ghi video khi phát hiện sự kiện";
                lblRecordSeconds.Text = en ? "Clip length (s)" : "Ghi video (giây)";
                lblRecordSeconds.AutoSize = true;
                label44.AutoSize = true;
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtLinkGhiHinh, "rtsp://user:matkhau@ip:554/...");
                new ToolTip { AutoPopDelay = 20000 }.SetToolTip(txtLinkGhiHinh,
                    "Luồng video dùng để cắt đoạn cảnh báo (ffmpeg đọc được). Mẫu theo hãng:\r\n" +
                    "  Hikvision: rtsp://user:pass@IP:554/Streaming/Channels/101\r\n" +
                    "  Dahua / KBVision: rtsp://user:pass@IP:554/cam/realmonitor?channel=1&subtype=0\r\n" +
                    "  Uniview: rtsp://user:pass@IP:554/unicast/c1/s0/live\r\n" +
                    "  Axis: rtsp://user:pass@IP/axis-media/media.amp\r\n" +
                    "Mật khẩu có ký tự đặc biệt (@ : / #) thì bấm \"Gợi ý\" để tự mã hóa.\r\n" +
                    "Camera nguồn là file video: nhập đường dẫn file.");
                if (en)
                {
                    btnGoiYLinkGhiHinh.Text = "Suggest";
                    lblGoiYLinkGhiHinh.Text = "Leave empty to use the camera source (live stream or video file).\r\nTo record another stream enter it, e.g. rtsp://admin:pass@192.168.1.64:554/Streaming/Channels/101";
                }

                // chỉ camera có bật chức năng AI (cảnh báo) mới cần ghi video: nhận dạng biển số / khuôn mặt thì không hiện tab
                foreach (CheckBox cb in new[] { chkVungCam, chkDamDong, chkVuKhi, chkDanhNhau, chkRoiViTri, chkNga, chkChay, chkCameraBiChe })
                    cb.CheckedChanged += (s, a) => CapNhatTabGhiVideo();
                CapNhatTabGhiVideo();
                // ô lấy luồng qua web nằm cuối khối "Tùy chọn hiển thị hình ảnh" (tab 2): chỉ khóa khi hãng/cổng không
                // thuộc nhóm đã kiểm chứng (Panasonic/PanasonicPro/IPRO, host:cổng khác 554), không ẩn tab
                chkQuaWeb.CheckedChanged += (s, a) => KhoiDongLaiPreviewQuaWeb();
                chkQuaWeb.Text = en ? "Fetch stream over web (web port, e.g. 82) instead of direct RTSP"
                                    : "Lấy luồng qua web (cổng web, vd 82) thay vì RTSP trực tiếp";
                if (currentCamera != null)
                {
                    cbxLuongVideo.SelectedIndex = 0;
                    cbxLuongVideo.Enabled = currentCamera.EnableDualStream;

                    //// start camera

                    if (AppState.configs.dsNhom.Count > 0)
                    {
                        for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                        {
                            if (AppState.configs.dsNhom[i] != "")
                                cbxNhom.Items.Add(AppState.configs.dsNhom[i]);
                        }
                    }
                    cbxNhom.SelectedIndex = 0;

                    cbxDiaDiem.Items.Add(StaticPool.language != "en-US" ? "Chưa xác định" : "Unknown");
                    if (MonitorPointService.diemGSs.Count > 0)
                    {
                        for (int i = 0; i < MonitorPointService.diemGSs.Count; i++)
                        {
                            if (MonitorPointService.diemGSs[i].TenDiemGS != "")
                                cbxDiaDiem.Items.Add(MonitorPointService.diemGSs[i].TenDiemGS);
                        }
                    }
                    cbxDiaDiem.SelectedIndex = 0;

                    if (currentCamera.LaneLocation != "")
                    {
                        cbxDiaDiem.Text = currentCamera.LaneLocation;
                    }

                    txtViTriCamera.Text = cbxDiaDiem.Text;

                    diemGS_current = MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(currentCamera.LaneLocation);

                    if (diemGS_current != null)
                    {
                        txtKinhDo.Text = STM_AnNinh.Core.Maps.MapView.FormatCoordinate(diemGS_current.KinhDo);
                        txtViDo.Text = STM_AnNinh.Core.Maps.MapView.FormatCoordinate(diemGS_current.ViDo);
                    }    
                    else
                    {
                        txtKinhDo.Text = "0";
                        txtViDo.Text = "0";
                    }

                    grbCameraInfo.Visible = true;
                    grbCameraInfo.Enabled = true;

                    chkFlipX.Checked = currentCamera.FlipX;
                    chkFlipY.Checked = currentCamera.FlipY;
                    chkRotate.Checked = currentCamera.Rotare90;

                    txtTextOverlay.Text = currentCamera.TextOverlay;

                    cbxFontColor.Text = currentCamera.TextOverlayColor.Name;
                    cbxTextOverlayLocation.SelectedIndex = (int)currentCamera.TextOverlayLocation;
                    StaticPool.SetValue(numOverlayFontSize, currentCamera.TextOverlaySize);

                    // ID do DB tự cấp, chỉ để xem
                    numCamID.Maximum = int.MaxValue;
                    numCamID.Enabled = false;
                    StaticPool.SetValue(numCamID, currentCamera.ID);
                    // GateID đã gỡ khỏi UI (vốn ẩn); giữ nguyên giá trị, không còn sửa từ form này

                    StaticPool.SetValue(numMinBSCao, currentCamera.MinPlateHeight);
                    StaticPool.SetValue(numMaxBSCao, currentCamera.MaxPlateHeight);
                    StaticPool.SetValue(numMinBSRong, currentCamera.MinPlateWidth);
                    StaticPool.SetValue(numMaxBSRong, currentCamera.MaxPlateWidth);

                    StaticPool.SetValue(numMinKMCao, currentCamera.MinFaceHeight);
                    StaticPool.SetValue(numMaxKMCao, currentCamera.MaxFaceHeight);
                    StaticPool.SetValue(numMinKMRong, currentCamera.MinFaceWidth);
                    StaticPool.SetValue(numMaxKMRong, currentCamera.MaxFaceWidth);

                    cbxDisplayRate.SelectedIndex = currentCamera.DisplayRate;

                    chkDisplayMotionRegions.Checked = currentCamera.DisplayMotionRegion;
                    chkDisplayRecognitionRegion.Checked = currentCamera.DisplayLPRRegion;

                    chkSuDung2Luong.Checked = currentCamera.EnableDualStream;
                    cbxLuongHienThi.SelectedIndex = currentCamera.DisplayStream;

                    if (currentCamera.EnableSnapshotDirect)
                    {
                        cbxLayAnh.SelectedIndex = 2;
                    }
                    else if (currentCamera.EnableDualStream)
                    {
                        if (currentCamera.DisplayStream == 0)
                            cbxLayAnh.SelectedIndex = 1;
                        else
                            cbxLayAnh.SelectedIndex = 0;
                    }
                    else
                        cbxLayAnh.SelectedIndex = 0;

                    cbxCaptureMode.SelectedIndex = currentCamera.CaptureMode;
                    //motion seting
                    gbxMotionSetting.Enabled = cbxCaptureMode.SelectedIndex == 1;
                    btnConfigMotion.Enabled = true;
                    StaticPool.SetValue(numMotionAlarmLevel, currentCamera.MotionAlarmLevel);
                    StaticPool.SetValue(numMotionDetectionInterval, currentCamera.MotionDetectionInterval);

                    LoadStorageFolderChoices(STM_AnNinh.Core.Storage.StorageFolders.SelectedBy(currentCamera.GPS));

                    if (currentCamera.GPS != "")
                    {                        
                        hieuUngAI_current = JsonConvert.DeserializeObject<HieuUngAI>(currentCamera.GPS);
                        cbxNhom.Text = hieuUngAI_current.tenNhom;

                        if (hieuUngAI_current.nguongChonTrackbarDoiChieu == -1)
                        {
                            radDiemDoiChieuMacDinh.Checked = true;
                            radDiemDoiChieuRieng.Checked = false;
                            panelGioiHan.Enabled = false;

                            StaticPool.SetValue(trackBar1, AppState.configs.nguongChonTrackbarDoiChieu);
                            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                        }
                        else
                        {
                            radDiemDoiChieuMacDinh.Checked = false;
                            radDiemDoiChieuRieng.Checked = true;
                            panelGioiHan.Enabled = true;
                            StaticPool.SetValue(trackBar1, hieuUngAI_current.nguongChonTrackbarDoiChieu);
                            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                        }

                        chkNDKhuonMat.Checked = hieuUngAI_current.isNDKhuonMat;
                        chkNDBienSo.Checked = hieuUngAI_current.isNDBienSo;
                        chkNDNguoiPar.Checked = panelParConfig.Visible = hieuUngAI_current.isDacTrungNguoi;
                        numParTimer.Value = Math.Max(numParTimer.Minimum, Math.Min(numParTimer.Maximum, hieuUngAI_current.timerDacTrungNguoi));
                        numParMinWidth.Value = Math.Max(numParMinWidth.Minimum, Math.Min(numParMinWidth.Maximum, hieuUngAI_current.minPARRong));
                        numParMaxWidth.Value = Math.Max(numParMaxWidth.Minimum, Math.Min(numParMaxWidth.Maximum, hieuUngAI_current.maxPARRong));
                        numParMinHeight.Value = Math.Max(numParMinHeight.Minimum, Math.Min(numParMinHeight.Maximum, hieuUngAI_current.minPARCao));
                        numParMaxHeight.Value = Math.Max(numParMaxHeight.Minimum, Math.Min(numParMaxHeight.Maximum, hieuUngAI_current.maxPARCao));
                        // Một vùng duy nhất: lấy vùng đầu tiên (cũ) làm vùng hiện tại.
                        parRegionPoints = new List<Point_xy>();
                        var vDau = (hieuUngAI_current.PARRegions ?? new List<ObjectPolygon>()).FirstOrDefault();
                        if (vDau != null && vDau.regions != null)
                            parRegionPoints.AddRange(vDau.regions);
                        CapNhatParVungInfo();
                        chkParShowRegion.Checked = currentCamera != null && currentCamera.DisplayMotionPolygon;
                        StaticPool.SetValue(numTGBS, hieuUngAI_current.timerBienSo);

                        StaticPool.SetValue(numIndexCamToanCanh, hieuUngAI_current.indexCamToanCanh);


                        // maSoDiemGS / maSoHuongGS đã gỡ khỏi UI (vốn ẩn); giữ nguyên giá trị đã nạp từ hieuUngAI_current

                        chkHienLogo.Checked = hieuUngAI_current.isHienLogo;

                        chkVungCam.Checked = panelAreaConfig.Visible = hieuUngAI_current.isVungCam;
                        chkDamDong.Checked = panelCrowdConfig.Visible = hieuUngAI_current.isDamDong;
                        StaticPool.SetValue(numTGKM, hieuUngAI_current.timerKhuonMat);
                        chkVuKhi.Checked = panelWeaponConfig.Visible = hieuUngAI_current.isVuKhi;
                        chkDanhNhau.Checked = panelFightConfig.Visible = hieuUngAI_current.isDanhNhau;
                        chkRoiViTri.Checked = panelLeaveConfig.Visible = hieuUngAI_current.isRoiDi;
                        chkNga.Checked = panelFallConfig.Visible = hieuUngAI_current.isNga;
                        chkChay.Checked = panelFireConfig.Visible = hieuUngAI_current.isChay;
                        chkCameraBiChe.Checked = panelCoveredConfig.Visible = hieuUngAI_current.isCameraBiChe;

                        txtLinkGhiHinh.Text = hieuUngAI_current.linkGhiHinh;
                        numRecordSeconds.Value = Math.Max(numRecordSeconds.Minimum, Math.Min(numRecordSeconds.Maximum, hieuUngAI_current.recordSeconds));
                        chkGhiVideo.Checked = hieuUngAI_current.isGhiVideo;
                        bool coTheQuaWeb = KhoiDongCamera.CoTheQuaWeb(currentCamera);
                        chkQuaWeb.Enabled = coTheQuaWeb;
                        chkQuaWeb.Checked = coTheQuaWeb && hieuUngAI_current.isQuaWeb;
                        if (!coTheQuaWeb)
                            new ToolTip { AutoPopDelay = 20000 }.SetToolTip(chkQuaWeb,
                                "Cơ chế qua web chỉ áp dụng cho Panasonic/PanasonicPro/i-PRO với địa chỉ dạng host:cổng khác 554.");
                        chkChayAi2.Checked = hieuUngAI_current.isChayAiKM2;

                    }
                    else
                    {
                        radDiemDoiChieuMacDinh.Checked = true;
                        radDiemDoiChieuRieng.Checked = false;
                        panelGioiHan.Enabled = false;

                        StaticPool.SetValue(trackBar1, AppState.configs.nguongChonTrackbarDoiChieu);
                        lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                        double tempNguongChinhXac = (trackBar1.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
                        lblScoreQuydoi.Text = StaticPool.language != "en-US" ? "[Score quy đổi: " : "[Score: " + tempNguongChinhXac.ToString("0.000") + "] ";
                    }

                    LoadAlertSettings(hieuUngAI_current);

                    // start camera; camera lỗi thì form vẫn phải nạp đủ để sửa cấu hình
                    try
                    {
                        fastRenderingCu = currentCamera.FastRendering;
                        currentCamera.FastRendering = false;
                        if (stopcameraOnClosing)
                            // preview trong form cũng đi đúng đường đã chọn: không tick thì Start() trực tiếp như cũ
                            KhoiDongCamera.Chay(currentCamera, hieuUngAI_current != null && hieuUngAI_current.isQuaWeb);
                        if (currentCamera.videoSourcePlayer != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                            panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                        }
                        // nạp xong thì mới cho tích ô qua web khởi động lại preview, nếu không
                        // việc gán chkQuaWeb.Checked ở trên sẽ kích nhầm và ngắt luồng vừa mở
                        daNapQuaWeb = true;
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Cài đặt ảnh - mở camera lỗi", ex);
                        loiCamera = ucCamera.MoTaLoiCamera(ex);
                    }
                }

                if (!StaticPool.isCoKhuonMat) chkNDKhuonMat.Checked = false;
                if (!StaticPool.isCoBienSo) chkNDBienSo.Checked = false;
                if (!StaticPool.isCoDamDong) chkDamDong.Checked = false;
                if (!StaticPool.isCoVungCam) chkVungCam.Checked = false;
                if (!StaticPool.isCoVuKhi) chkVuKhi.Checked = false;
                if (!StaticPool.isCoNga) chkNga.Checked = false;
                if (!StaticPool.isCoKhoiChay) chkChay.Checked = false;
                if (!StaticPool.isCoCamChe) chkCameraBiChe.Checked = false;
                if (!StaticPool.isCoDanhNhau) chkDanhNhau.Checked = false;
                if (!StaticPool.isCoNguoiRoiViTri) chkRoiViTri.Checked = false;
                if (!StaticPool.isCoNguoiPar) chkNDNguoiPar.Checked = false;

                if (StaticPool.allowCamToanCanh)
                {
                    panelCAMTC.Visible = true;
                }
                else
                {
                    panelCAMTC.Visible = false;
                    StaticPool.SetValue(numIndexCamToanCanh, -1);
                }

                // Hàng + tab PAR đã khai trong Designer; LayoutFeatureList() dồn lại và
                // ẩn hàng/tab khi tính năng chưa bật (bản tách: PersonDetectionSupported = false).
                LayoutFeatureList();
                SyncFeatureTabs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }

            // báo sau khi form đã hiện lên, để hộp thoại không nằm trước một form chưa vẽ
            if (loiCamera != null)
                BeginInvoke((Action)(() => MessageBox.Show(this, "Không mở được camera:\n" + loiCamera, "Lỗi camera",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)));
        }

        /// <summary>Mỗi chức năng AI: ô bật/tắt, dòng chọn bên trái, tab bên phải, khung cài đặt (chỉ hiện khi đã tích), cờ của phần mềm.</summary>
        private (CheckBox chk, Button row, TabPage detail, Control config, bool available)[] FeatureItems()
        {
            var items = new List<(CheckBox chk, Button row, TabPage detail, Control config, bool available)>
            {
                (chkNDKhuonMat, btnSelectFace, tabFace, panelFaceConfig, StaticPool.isCoKhuonMat),
                (chkNDBienSo, btnSelectPlate, tabPlate, panelPlateConfig, StaticPool.isCoBienSo),
                (chkDamDong, btnSelectCrowd, tabCrowd, panelCrowdConfig, StaticPool.isCoDamDong),
                (chkVungCam, btnSelectArea, tabArea, panelAreaConfig, StaticPool.isCoVungCam),
                (chkVuKhi, btnSelectWeapon, tabWeapon, panelWeaponConfig, StaticPool.isCoVuKhi),
                (chkNga, btnSelectFall, tabFall, panelFallConfig, StaticPool.isCoNga),
                (chkChay, btnSelectFire, tabFire, panelFireConfig, StaticPool.isCoKhoiChay),
                (chkCameraBiChe, btnSelectCovered, tabCovered, panelCoveredConfig, StaticPool.isCoCamChe),
                (chkDanhNhau, btnSelectFight, tabFight, panelFightConfig, StaticPool.isCoDanhNhau),
                (chkRoiViTri, btnSelectLeave, tabLeave, panelLeaveConfig, StaticPool.isCoNguoiRoiViTri),
                (chkNDNguoiPar, btnSelectPar, tabPar, panelParConfig, STM_AnNinh.Core.Stores.FeatureConfig.PersonDetectionSupported && StaticPool.isCoNguoiPar),
            };
            return items.ToArray();
        }

        /// <summary>Ẩn chức năng phần mềm không bật, dồn danh sách lên sát nhau rồi chọn sẵn một chức năng.</summary>
        private void LayoutFeatureList()
        {
            // trong Designer mỗi chức năng là một tab để dễ sửa; lúc chạy chọn bằng danh sách bên trái nên ẩn hàng tab
            tabDetail.Multiline = false;
            tabDetail.Appearance = TabAppearance.FlatButtons;
            tabDetail.SizeMode = TabSizeMode.Fixed;
            tabDetail.ItemSize = new Size(0, 1);
            tabDetail.Region = new Region(tabDetail.DisplayRectangle);   // cắt viền xám quanh trang tab

            var items = FeatureItems();
            int step = items[1].row.Top - items[0].row.Top;
            int rowTop = items[0].row.Top;
            int checkOffset = items[0].chk.Top - items[0].row.Top;
            int rowLeft = items[0].row.Left, rowWidth = items[0].row.Width, rowHeight = items[0].row.Height;
            int chkLeft = items[0].chk.Left, chkWidth = items[0].chk.Width, chkHeight = items[0].chk.Height;
            int lastVisibleTop = -1, lastVisibleHeight = 0;
            foreach (var item in items)
            {
                // Khóa Left/Width/Height theo hàng đầu tiên (Designer) cho mọi hàng.
                item.row.Left = rowLeft; item.row.Width = rowWidth; item.row.Height = rowHeight;
                item.row.Top = rowTop;
                item.chk.Left = chkLeft; item.chk.Width = chkWidth; item.chk.Height = chkHeight;
                item.chk.Top = rowTop + checkOffset;
                item.chk.Visible = item.row.Visible = item.available;
                if (!item.available) continue;
                lastVisibleTop = item.row.Top;
                lastVisibleHeight = item.row.Height;
                rowTop += step;
            }
            if (lastVisibleTop >= 0)
                groupBox4.Height = Math.Max(groupBox4.Height, lastVisibleTop + lastVisibleHeight + 6);
            // panelDetail/tabDetail cao cố định trong Designer; với 11 hàng thì khung phải cao hơn
            // để hàng cuối không bị đè lên panelCAMTC/panelDetail.
            int needExtra = lastVisibleTop >= 0 ? lastVisibleTop + lastVisibleHeight - 340 : 0;
            if (needExtra > 0)
            {
                panelDetail.Height += needExtra;
                tabDetail.Height = Math.Min(tabDetail.Height + needExtra, panelDetail.Height - tabDetail.Top - 2);
            }
            panelCAMTC.Visible = StaticPool.allowCamToanCanh;

            // ưu tiên chức năng camera đang bật, không có thì chức năng đầu tiên
            var selected = items.FirstOrDefault(i => i.available && i.chk.Checked);
            if (selected.row == null) selected = items.FirstOrDefault(i => i.available);
            panelDetail.Visible = selected.row != null;
            if (selected.row != null) SelectFeature(selected.row);
        }

        // Hiện/ẩn tab bên phải theo cờ tính năng; LayoutFeatureList chỉ dồn vị trí, không ẩn tab.
        private void SyncFeatureTabs()
        {
            foreach (var item in FeatureItems())
                item.detail.Visible = item.available;
        }

        private void SelectFeature(Button row)
        {
            foreach (var item in FeatureItems())
            {
                bool selected = item.row == row;
                item.row.BackColor = selected ? Color.FromArgb(220, 235, 252) : Color.White;
                if (!selected) continue;

                tabDetail.SelectedTab = item.detail;
                lblDetailTitle.Text = item.row.Text;
                // hai dòng ghi chú hiện ở đầu tab đang xem, khi chưa có khung cấu hình
                lblDetailHint.Parent = lblDetailLocked.Parent = item.detail;
                lblDetailHint.Location = lblDetailLocked.Location = new Point(6, 8);
                item.config.Visible = item.chk.Checked;
                lblDetailHint.Visible = !item.chk.Checked && item.chk.Enabled;
                lblDetailLocked.Visible = !item.chk.Enabled;
                if (lblDetailLocked.Visible) lblDetailLocked.BringToFront();
                else if (lblDetailHint.Visible) lblDetailHint.BringToFront();
            }
        }

        private void btnSelectFeature_Click(object sender, EventArgs e) => SelectFeature((Button)sender);

        private void chkFeature_Click(object sender, EventArgs e)
        {
            foreach (var item in FeatureItems())
                if (item.chk == sender) SelectFeature(item.row);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmImageSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (currentCamera != null)
            {
                try
                {
                    panel1.Controls.Clear();
                    if (fastRenderingCu.HasValue)
                        currentCamera.FastRendering = fastRenderingCu.Value;

                    if (stopcameraOnClosing)
                    {
                        // đóng phiên chuyển tiếp trước khi ngắt luồng, không thì trình phát treo chờ dữ liệu từ camera
                        KhoiDongCamera.ChuanBiNgat(currentCamera);
                        currentCamera.SignalToStop();
                        currentCamera.Stop();
                    }
                }
                catch (Exception ex)
                {
                    // ngắt camera lỗi không được chặn việc đóng form
                    AppLog.Add(LogType.Error, LogModule.UI, "Cài đặt ảnh - ngắt camera lỗi", ex);
                }
            }
        }

        private void btnSaveLane_Click(object sender, EventArgs e)
        {
            try
            {         
                if (currentCamera != null)
                {
                    currentCamera.FlipX = chkFlipX.Checked;
                    currentCamera.FlipY = chkFlipY.Checked;
                    currentCamera.Rotare90 = chkRotate.Checked;
                    currentCamera.TextOverlay = txtTextOverlay.Text;
                    currentCamera.TextOverlayColor = Color.FromName(cbxFontColor.Text);
                    currentCamera.TextOverlayLocation = (TextOverlayLocation)cbxTextOverlayLocation.SelectedIndex;
                    currentCamera.TextOverlaySize = (int)numOverlayFontSize.Value;
                    currentCamera.LaneLocation = cbxDiaDiem.Text;

                    currentCamera.DisplayRate = cbxDisplayRate.SelectedIndex;
                    currentCamera.DisplayStream = cbxLuongHienThi.SelectedIndex;
                    if (cbxLayAnh.SelectedIndex == 2)
                        currentCamera.EnableSnapshotDirect = true;
                    else
                        currentCamera.EnableSnapshotDirect = false;

                    currentCamera.MinPlateHeight = (int)numMinBSCao.Value;
                    currentCamera.MaxPlateHeight = (int)numMaxBSCao.Value;
                    currentCamera.MinPlateWidth = (int)numMinBSRong.Value;
                    currentCamera.MaxPlateWidth = (int)numMaxBSRong.Value;

                    currentCamera.MinFaceHeight = (int)numMinKMCao.Value;
                    currentCamera.MaxFaceHeight = (int)numMaxKMCao.Value;
                    currentCamera.MinFaceWidth = (int)numMinKMRong.Value;
                    currentCamera.MaxFaceWidth = (int)numMaxKMRong.Value;

                    HieuUngAI hieuUngAI = hieuUngAI_current;
                    SaveAlertSettings(hieuUngAI);

                    hieuUngAI.tenNhom = cbxNhom.Text;

                    if (radDiemDoiChieuMacDinh.Checked)
                        hieuUngAI.nguongChonTrackbarDoiChieu = -1;
                    else
                    {
                        hieuUngAI.nguongChonTrackbarDoiChieu = (int)trackBar1.Value;
                    }

                    hieuUngAI.isNDKhuonMat = chkNDKhuonMat.Checked;
                    hieuUngAI.isNDBienSo = chkNDBienSo.Checked;
                    hieuUngAI.isDacTrungNguoi = chkNDNguoiPar.Checked;
                    hieuUngAI.timerDacTrungNguoi = (int)numParTimer.Value;
                    hieuUngAI.minPARRong = (int)numParMinWidth.Value;
                    hieuUngAI.maxPARRong = (int)numParMaxWidth.Value;
                    hieuUngAI.minPARCao = (int)numParMinHeight.Value;
                    hieuUngAI.maxPARCao = (int)numParMaxHeight.Value;
                    hieuUngAI.PARRegions = parRegionPoints.Count == 0
                        ? new List<ObjectPolygon>()
                        : new List<ObjectPolygon> { new ObjectPolygon { tenPolygon = "Vùng PAR", regions = new List<Point_xy>(parRegionPoints) } };
                   
                    hieuUngAI.indexCamToanCanh = (int)numIndexCamToanCanh.Value;
                    hieuUngAI.timerKhuonMat = (int)numTGKM.Value;
                    hieuUngAI.timerBienSo = (int)numTGBS.Value;
                    hieuUngAI.viTriCamera = txtTextOverlay.Text;
                    hieuUngAI.isHienLogo = chkHienLogo.Checked;
                    
                    hieuUngAI.isVungCam = chkVungCam.Checked;
                    hieuUngAI.isDamDong = chkDamDong.Checked;
                
                    hieuUngAI.isVuKhi = chkVuKhi.Checked;
                    hieuUngAI.isDanhNhau = chkDanhNhau.Checked;
                    hieuUngAI.isRoiDi = chkRoiViTri.Checked;
                    hieuUngAI.isNga = chkNga.Checked;
                    hieuUngAI.isChay = chkChay.Checked;
                    hieuUngAI.isCameraBiChe = chkCameraBiChe.Checked;

                    // chưa chọn địa điểm giám sát (diemGS_current = null) thì giữ nguyên kinh độ/vĩ độ cũ
                    if (diemGS_current != null)
                    {
                        hieuUngAI.kinhDo = STM_AnNinh.Core.Maps.MapView.FormatCoordinate(diemGS_current.KinhDo);
                        hieuUngAI.viDo = STM_AnNinh.Core.Maps.MapView.FormatCoordinate(diemGS_current.ViDo);
                    }
                    hieuUngAI.linkGhiHinh = txtLinkGhiHinh.Text;
                    hieuUngAI.recordSeconds = (int)numRecordSeconds.Value;
                    hieuUngAI.isGhiVideo = chkGhiVideo.Checked;
                    // chỉ ghi khi ô được phép chọn; ô bị khóa (hãng/cổng không đủ điều kiện) thì giữ giá trị cũ
                    if (chkQuaWeb.Enabled)
                        hieuUngAI.isQuaWeb = chkQuaWeb.Checked;
                    if (cboStorageFolder.SelectedIndex >= 0)
                        hieuUngAI.storageFolder = storageChoices[cboStorageFolder.SelectedIndex];

                    hieuUngAI.isChayAiKM2 = chkChayAi2.Checked;

                    currentCamera.GPS = JsonConvert.SerializeObject(hieuUngAI, Formatting.Indented);
               
                    currentCamera.DisplayMotionRegion = chkDisplayMotionRegions.Checked;


                    currentCamera.CaptureMode = cbxCaptureMode.SelectedIndex;

                    currentCamera.MotionDetectionInterval = (int)numMotionDetectionInterval.Value;
                    currentCamera.MotionAlarmLevel = (int)numMotionAlarmLevel.Value;
                    //currentCamera.

                    currentCamera.DisplayLPRRegion = chkDisplayRecognitionRegion.Checked ;

                    currentCamera.LPRRegionColor = Color.DimGray;
                    currentCamera.RecognitionRegionColor = Color.Orange;
                    currentCamera.MotionPolygonColor = Color.Orange;        // sử dụng cho vùng cấm

                    CameraSetupService.SaveCameraConfigFile();
                    CameraSetupService.LoadCameraConfigFile();

                    btnSaveImageSetting.Enabled = false;

                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void chkFlipX_CheckedChanged(object sender, EventArgs e)
        {
            txtViTriCamera.Text = cbxDiaDiem.Text;

            diemGS_current = MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(cbxDiaDiem.Text);

            if (diemGS_current != null)
            {
                txtKinhDo.Text = STM_AnNinh.Core.Maps.MapView.FormatCoordinate(diemGS_current.KinhDo);
                txtViDo.Text = STM_AnNinh.Core.Maps.MapView.FormatCoordinate(diemGS_current.ViDo);
            }
            else
            {
                txtKinhDo.Text = "0";
                txtViDo.Text = "0";
            }

            btnSaveImageSetting.Enabled = true;
        }

        private void numOverlayFontSize_MouseDown(object sender, MouseEventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void cbxFontColor_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                e.DrawBackground();
                e.DrawFocusRectangle();
                return;
            }

            Color currentColor = Color.FromName(cbxFontColor.Items[e.Index].ToString());

            Rectangle colorSize = new Rectangle(2, e.Bounds.Top + 2, 20, e.Bounds.Height - 4);

            e.DrawBackground(); //Draw Item's Background
            e.DrawFocusRectangle(); //Draw Item's Focus Rectangle

            e.Graphics.FillRectangle(new SolidBrush(currentColor), colorSize);
            e.Graphics.DrawString(currentColor.Name, cbxFontColor.Font, Brushes.Black, 24, ((e.Bounds.Height - cbxFontColor.Font.Height) / 2) + e.Bounds.Top);
        }

        private void chkEnablePlateLocation_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (currentCamera != null)
            {
                Bitmap currentVideoFrame = currentCamera.GetCurrentVideoFrame();
                if (currentCamera.Description != "" && currentCamera.Description.Contains("http"))
                    currentVideoFrame = ImageService.DownloadImage(currentCamera.Description, currentCamera.Login, currentCamera.Password);

                if (currentVideoFrame != null)
                {
                    MotionRegionsForm form = new MotionRegionsForm();
                    form.VideoFrame = currentVideoFrame;
                    form.MotionRectangles = currentCamera.GetLPRRectangles();

                    // show the dialog
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        Rectangle[] rects = form.MotionRectangles;

                        if (rects.Length == 0)
                            rects = null;

                        currentCamera.LPRRegions = currentCamera.GetLPRRegions(rects);

                        CameraSetupService.SaveCameraConfigFile();
                    }
                }
            }
        }

        private void cbxLuongVideo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                panel1.Controls.Clear();
                if (currentCamera.videoSourcePlayer != null)
                {
                    ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                    panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                }
            }
        }

        private void btnCamera1_Snap_Click(object sender, EventArgs e)
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                // Description chỉ là URL snapshot khi chứa "http"; nếu chứa chữ khác (vd còn sót mô tả nguồn video
                // "D:\...mp4 - [ VideoFile ]") thì chụp từ luồng video như bình thường
                if (!string.IsNullOrEmpty(currentCamera.Description) && currentCamera.Description.Contains("http"))
                {
                    Bitmap bmp = null;
                    sw.Start();
                    {
                        if (currentCamera.CameraType == CameraType.AvigilonH264)
                        {
                            bmp = ImageService.DownloadImageRotate(currentCamera.Description, currentCamera.Login, currentCamera.Password);
                        }
                        else
                            bmp = ImageService.DownloadImage(currentCamera.Description, currentCamera.Login, currentCamera.Password);
                    }

                    sw.Stop();
                    picDownload.Image = bmp;
                    if (bmp != null)
                        lblThongTin.Text = "Snapshot http; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                    else
                        lblThongTin.Text = "Snapshot http; Failed!";
                }
                else
                {                    
                    Bitmap bmp = null;
                    sw.Start();
                    if (cbxLayAnh.SelectedIndex == 2)
                    {
                        bmp = currentCamera.GetSnapshotImage();
                        sw.Stop();
                        picDownload.Image = bmp;
                        if (bmp != null)
                            lblThongTin.Text = "Snapshot dll; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                        else
                            lblThongTin.Text = "Snapshot dll; Failed!";
                    }
                    else
                    {
                        if (cbxLayAnh.SelectedIndex == 1 && currentCamera.EnableDualStream && currentCamera.FPS2 > 0)
                        {     
                            bmp = currentCamera.GetCurrentVideoFrameFromStream2();
                            sw.Stop();
                            picDownload.Image = bmp;
                            if (bmp != null)
                                lblThongTin.Text = "Stream 2; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                            else
                                lblThongTin.Text = "Stream 2; Failed!";
                        }
                        else if (cbxLayAnh.SelectedIndex == 0)
                        {                   
                            bmp = currentCamera.GetCurrentVideoFrame();
                            sw.Stop();
                            picDownload.Image = bmp;
                            if (bmp != null)
                                lblThongTin.Text = "Stream 1; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                            else
                                lblThongTin.Text = "Stream 1; Failed!";
                        }
                        else
                        {
                            sw.Stop();
                            picDownload.Image = null;
                            lblThongTin.Text = "No image; Time: " + sw.ElapsedMilliseconds.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void radDiemDoiChieuMacDinh_CheckedChanged(object sender, EventArgs e)
        {
            panelGioiHan.Enabled = radDiemDoiChieuRieng.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString("0.000") + " ] ";

            btnSaveImageSetting.Enabled = true;
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar1, 55);
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString("0.000") + " ] ";
            btnSaveImageSetting.Enabled = true;
        }

        /// <summary>Đưa cấu hình cảnh báo đã lưu của camera lên các ô trên từng tab.</summary>
        private void LoadAlertSettings(HieuUngAI ai)
        {
            StaticPool.SetValue(numCrowdMinPeople, ai.soNguoiDamDong);
            StaticPool.SetValue(numCrowdInterval, ai.timerDamDong);
            StaticPool.SetValue(numCrowdLock, ai.tgKhoaGiua2CBDamDongLienTiep);
            SelectOption(cbxCrowdAlgorithm, ai.thuatToanDamDong);

            StaticPool.SetValue(numAreaInterval, ai.timerVungCam);
            StaticPool.SetValue(numAreaLock, ai.tgKhoaGiua2CBVungCamLienTiep);
            SelectOption(cbxAreaAlgorithm, ai.thuatToanVungCam);
            dtpAreaFrom.Value = DateTime.Today.Add(ai.BatDauVungCam);
            dtpAreaTo.Value = DateTime.Today.Add(ai.KetThucVungCam);

            StaticPool.SetValue(numWeaponInterval, ai.timerVuKhi);
            StaticPool.SetValue(numWeaponLock, ai.tgKhoaGiua2CBVuKhiLienTiep);
            SelectOption(cbxWeaponAlgorithm, ai.thuatToanVuKhi);

            StaticPool.SetValue(numFallInterval, ai.timerNga);
            StaticPool.SetValue(numFallLock, ai.tgKhoaGiua2CBNgaLienTiep);
            SelectOption(cbxFallAlgorithm, ai.thuatToanNga);

            StaticPool.SetValue(numFireInterval, ai.timerKhoiChay);
            StaticPool.SetValue(numFireLock, ai.tgKhoaGiua2CBKhoiChayLienTiep);
            chkFireSplitFrame.Checked = ai.chiaNhoKhungHinh;
            chkFireRecheck.Checked = ai.reCheck;
            chkFireLimitRegion.Checked = btnFireDraw.Visible = ai.gioiHan;
            StaticPool.SetValue(trkFireMinConfidence, ai.fireMinConfidence);
            StaticPool.SetValue(trkSmokeMinConfidence, ai.smokeMinConfidence);
            chkFireSigLIP.Checked = ai.siglipRecheck;
            StaticPool.SetValue(trkFireSigLIPScore, ai.siglipMinScore);
            lblFireSigLIPScore.Enabled = trkFireSigLIPScore.Enabled = lblFireSigLIPScoreValue.Enabled = ai.siglipRecheck;

            StaticPool.SetValue(numCoveredInterval, ai.timerCameraBiChe);
            StaticPool.SetValue(numCoveredLock, ai.tgKhoaGiua2CBCamCheLienTiep);
            SetTime(dtpCoveredFrom, ai.dtpCamCheTimeFrom);
            SetTime(dtpCoveredTo, ai.dtpCamCheTimeTo);
            StaticPool.SetValue(numCoveredSameColor, ai.nguongCamCheDongMau);
            StaticPool.SetValue(numCoveredRed, ai.nguongCamCheRed);
            chkCoveredLimitRegion.Checked = btnCoveredRegion.Visible = ai.isVungKiemTraCamChe;
            SelectOption(cbxCoveredFramesYes, ai.soFrameHinhLienTiepXacNhanBiChe);
            SelectOption(cbxCoveredFramesNo, ai.soFrameHinhLienTiepXacNhanKoChe);

            StaticPool.SetValue(numFightInterval, ai.timerDanhNhau);
            StaticPool.SetValue(numFightLock, ai.tgKhoaGiua2CBDanhNhauLienTiep);
            SelectOption(cbxFightAlgorithm, ai.thuatToanDanhNhau);
            txtFightConfidence.Text = ai.confidenceDanhNhau.ToString();
            StaticPool.SetValue(numFightMinCount, ai.ghSoLanCanhBaoDanhNhau);
            chkFightResize.Checked = ai.isResizeAnhDanhNhau;
            StaticPool.SetValue(numFightWidth, ai.widthAnhDanhNhauResize);
            StaticPool.SetValue(numFightHeight, ai.heightAnhDanhNhauResize);
            chkFightCheckVehicle.Checked = ai.isKiemTraPhuongTienTrongKhungCanhDanhNhau;

            StaticPool.SetValue(numLeaveInterval, ai.timerRoiDi);
            StaticPool.SetValue(numLeaveLock, ai.tgKhoaGiua2CBRoiDiLienTiep);

            // hai ô "hiện vùng trên camera" dùng chung một thuộc tính của camera
            chkAreaShowRegion.Checked = chkLeaveShowRegion.Checked = currentCamera != null && currentCamera.DisplayMotionPolygon;
        }

        /// <summary>Ghi các ô trên tab vào cấu hình camera. Vùng vẽ đã được ghi ngay khi vẽ xong.</summary>
        private void SaveAlertSettings(HieuUngAI ai)
        {
            ai.soNguoiDamDong = (int)numCrowdMinPeople.Value;
            ai.timerDamDong = (int)numCrowdInterval.Value;
            ai.tgKhoaGiua2CBDamDongLienTiep = (int)numCrowdLock.Value;
            ai.thuatToanDamDong = OptionOr(cbxCrowdAlgorithm, ai.thuatToanDamDong);

            ai.timerVungCam = (int)numAreaInterval.Value;
            ai.tgKhoaGiua2CBVungCamLienTiep = (int)numAreaLock.Value;
            ai.thuatToanVungCam = OptionOr(cbxAreaAlgorithm, ai.thuatToanVungCam);
            ai.BatDauVungCam = dtpAreaFrom.Value.TimeOfDay;
            ai.KetThucVungCam = dtpAreaTo.Value.TimeOfDay;

            ai.timerVuKhi = (int)numWeaponInterval.Value;
            ai.tgKhoaGiua2CBVuKhiLienTiep = (int)numWeaponLock.Value;
            ai.thuatToanVuKhi = OptionOr(cbxWeaponAlgorithm, ai.thuatToanVuKhi);

            ai.timerNga = (int)numFallInterval.Value;
            ai.tgKhoaGiua2CBNgaLienTiep = (int)numFallLock.Value;
            ai.thuatToanNga = OptionOr(cbxFallAlgorithm, ai.thuatToanNga);

            ai.timerKhoiChay = (int)numFireInterval.Value;
            ai.tgKhoaGiua2CBKhoiChayLienTiep = (int)numFireLock.Value;
            ai.chiaNhoKhungHinh = chkFireSplitFrame.Checked;
            ai.reCheck = chkFireRecheck.Checked;
            ai.gioiHan = chkFireLimitRegion.Checked;
            ai.fireMinConfidence = trkFireMinConfidence.Value;
            ai.smokeMinConfidence = trkSmokeMinConfidence.Value;
            ai.siglipRecheck = chkFireSigLIP.Checked;
            ai.siglipMinScore = trkFireSigLIPScore.Value;

            ai.timerCameraBiChe = (int)numCoveredInterval.Value;
            ai.tgKhoaGiua2CBCamCheLienTiep = (int)numCoveredLock.Value;
            ai.dtpCamCheTimeFrom = dtpCoveredFrom.Value;
            ai.dtpCamCheTimeTo = dtpCoveredTo.Value;
            ai.nguongCamCheDongMau = (int)numCoveredSameColor.Value;
            ai.nguongCamCheRed = (int)numCoveredRed.Value;
            ai.isVungKiemTraCamChe = chkCoveredLimitRegion.Checked;
            ai.soFrameHinhLienTiepXacNhanBiChe = OptionOr(cbxCoveredFramesYes, ai.soFrameHinhLienTiepXacNhanBiChe);
            ai.soFrameHinhLienTiepXacNhanKoChe = OptionOr(cbxCoveredFramesNo, ai.soFrameHinhLienTiepXacNhanKoChe);

            ai.timerDanhNhau = (int)numFightInterval.Value;
            ai.tgKhoaGiua2CBDanhNhauLienTiep = (int)numFightLock.Value;
            ai.thuatToanDanhNhau = OptionOr(cbxFightAlgorithm, ai.thuatToanDanhNhau);
            // gõ sai hoặc để trống thì giữ độ tin cậy cũ
            if (float.TryParse(txtFightConfidence.Text, out float confidence))
                ai.confidenceDanhNhau = confidence;
            ai.ghSoLanCanhBaoDanhNhau = (int)numFightMinCount.Value;
            ai.isResizeAnhDanhNhau = chkFightResize.Checked;
            ai.widthAnhDanhNhauResize = (int)numFightWidth.Value;
            ai.heightAnhDanhNhauResize = (int)numFightHeight.Value;
            ai.isKiemTraPhuongTienTrongKhungCanhDanhNhau = chkFightCheckVehicle.Checked;

            ai.timerRoiDi = (int)numLeaveInterval.Value;
            ai.tgKhoaGiua2CBRoiDiLienTiep = (int)numLeaveLock.Value;
        }

        private void trkMinConfidence_ValueChanged(object sender, EventArgs e)
        {
            lblFireMinConfidenceValue.Text = trkFireMinConfidence.Value + "%";
            lblSmokeMinConfidenceValue.Text = trkSmokeMinConfidence.Value + "%";
            btnSaveImageSetting.Enabled = true;
        }

        private static void SelectOption(ComboBox box, int index)
        {
            box.SelectedIndex = index >= 0 && index < box.Items.Count ? index : -1;
        }

        private static int OptionOr(ComboBox box, int current) => box.SelectedIndex >= 0 ? box.SelectedIndex : current;

        private static void SetTime(DateTimePicker picker, DateTime value)
        {
            if (value >= picker.MinDate && value <= picker.MaxDate) picker.Value = value;
        }

        private void chkShowRegion_Click(object sender, EventArgs e)
        {
            bool show = ((CheckBox)sender).Checked;
            chkAreaShowRegion.Checked = chkLeaveShowRegion.Checked = show;
            chkParShowRegion.Checked = show;
            if (currentCamera != null)
                currentCamera.DisplayMotionPolygon = show;
        }

        // PAR dùng chung cờ DisplayMotionPolygon; chỉ đổi khi bấm, không đổi lúc nạp form.
        private void chkParShowRegion_Click(object sender, EventArgs e)
        {
            if (currentCamera != null)
                currentCamera.DisplayMotionPolygon = chkParShowRegion.Checked;
            chkAreaShowRegion.Checked = chkLeaveShowRegion.Checked = chkParShowRegion.Checked;
        }

        private void chkFireLimitRegion_CheckedChanged(object sender, EventArgs e)
        {
            btnFireDraw.Visible = chkFireLimitRegion.Checked;
        }

        // chỉ khi người dùng bấm mới đổi việc hiện vùng trên camera, không đổi lúc nạp form
        private void chkFireLimitRegion_Click(object sender, EventArgs e)
        {
            if (currentCamera != null)
                currentCamera.DisplayMotionPolygon = chkFireLimitRegion.Checked;
            chkAreaShowRegion.Checked = chkLeaveShowRegion.Checked = chkFireLimitRegion.Checked;
        }

        private void chkCoveredLimitRegion_CheckedChanged(object sender, EventArgs e)
        {
            btnCoveredRegion.Visible = chkCoveredLimitRegion.Checked;
        }

        private void btnAreaDraw_Click(object sender, EventArgs e) =>
            DrawRegion(hieuUngAI_current.polyVungCam, poly => hieuUngAI_current.polyVungCam = poly);

        private void btnFireDraw_Click(object sender, EventArgs e) =>
            DrawRegion(hieuUngAI_current.polyVungChay, poly => hieuUngAI_current.polyVungChay = poly);

        private void btnLeaveDraw_Click(object sender, EventArgs e) =>
            DrawRegion(hieuUngAI_current.polyRoiDi, poly => hieuUngAI_current.polyRoiDi = poly);

        // Một vùng duy nhất như các AI khác: mở cửa sổ vẽ vùng trên hình camera;
        // vùng đang có được nạp sẵn để sửa/xóa (xóa = vẽ lại rồi bấm Đồng ý với vùng rỗng).
        private void btnParDraw_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCamera == null) return;
                var current = new List<Point>();
                foreach (var p in parRegionPoints) current.Add(new Point { X = p.x, Y = p.y });
                using (var form = new frmVungHienThiGiamSat())
                {
                    form.CurrentCamera = currentCamera;
                    form.polyGioiHan = current;
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    parRegionPoints = new List<Point_xy>();
                    foreach (var p in form.polyGioiHan ?? new List<Point>())
                        parRegionPoints.Add(new Point_xy { x = p.X, y = p.Y });
                    CapNhatParVungInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void CapNhatParVungInfo()
        {
            lblParVungInfo.Text = parRegionPoints.Count == 0
                ? "Chưa có vùng: bấm Vẽ vùng để vẽ trên hình camera."
                : string.Format("Đã có vùng ({0} điểm): {1}", parRegionPoints.Count, PARBoundingBoxTuPolygon(parRegionPoints));
        }

        /// <summary>Mở cửa sổ vẽ vùng trên hình camera; bấm Đồng ý thì nhận vùng mới.</summary>
        private void DrawRegion(List<Point> current, Action<List<Point>> apply)
        {
            try
            {
                if (currentCamera == null) return;
                using (var form = new frmVungHienThiGiamSat())
                {
                    form.CurrentCamera = currentCamera;
                    form.polyGioiHan = current;
                    if (form.ShowDialog(this) == DialogResult.OK)
                        apply(form.polyGioiHan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnCoveredRegion_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCamera == null) return;

                Bitmap frame = currentCamera.GetCurrentVideoFrame();
                if (currentCamera.Description != "" && currentCamera.Description.Contains("http"))
                    frame = ImageService.DownloadImage(currentCamera.Description, currentCamera.Login, currentCamera.Password);
                if (frame == null) return;

                using (var form = new MotionRegionsForm())
                {
                    form.VideoFrame = frame;
                    Rectangle current = hieuUngAI_current.recVungKiemTraCamChe;
                    if (current != Rectangle.Empty)
                        form.MotionRectangles = new[] { current };
                    if (form.ShowDialog(this) != DialogResult.OK) return;

                    Rectangle[] rects = form.MotionRectangles;
                    hieuUngAI_current.recVungKiemTraCamChe = rects.Length == 0 ? Rectangle.Empty : rects[0];
                    if (rects.Length > 1)
                        MessageBox.Show(this, StaticPool.language != "en-US" ? "Chỉ lấy 1 vùng giới hạn" : "Only one area is used",
                            StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void chkDanhNhau_CheckedChanged(object sender, EventArgs e)
        {
            panelFightConfig.Visible = chkDanhNhau.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkVungCam_CheckedChanged(object sender, EventArgs e)
        {
            panelAreaConfig.Visible = chkVungCam.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkDamDong_CheckedChanged(object sender, EventArgs e)
        {
            panelCrowdConfig.Visible = chkDamDong.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkVuKhi_CheckedChanged(object sender, EventArgs e)
        {
            panelWeaponConfig.Visible = chkVuKhi.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkNga_CheckedChanged(object sender, EventArgs e)
        {
            panelFallConfig.Visible = chkNga.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkChay_CheckedChanged(object sender, EventArgs e)
        {
            panelFireConfig.Visible = chkChay.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkCameraBiChe_CheckedChanged(object sender, EventArgs e)
        {
            panelCoveredConfig.Visible = chkCameraBiChe.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           string cauhinhai = JsonConvert.SerializeObject(hieuUngAI_current, Formatting.Indented);
            Clipboard.SetText(cauhinhai);
            File.WriteAllText("configaianninh.json", cauhinhai);
        }

        private void chkNDKhuonMat_CheckedChanged(object sender, EventArgs e)
        {
            panelFaceConfig.Visible = chkNDKhuonMat.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkNDBienSo_CheckedChanged(object sender, EventArgs e)
        {
            panelPlateConfig.Visible = chkNDBienSo.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void btnThongTinDiemGS_Click(object sender, EventArgs e)
        {
            if (diemGS_current == null)
            {
                // tên vị trí của camera không trùng điểm giám sát nào (điểm giám sát là danh mục riêng, tbl_monitoring_points)
                MessageBox.Show(StaticPool.language != "en-US"
                    ? "Vị trí camera này chưa có trong danh sách điểm giám sát nên không có thông tin chi tiết."
                    : "This camera location is not in the monitoring point list, so there is no detail to show.",
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            frmChiTietDiemGS frm = new frmChiTietDiemGS();
            frm.DiemGiamSat = diemGS_current;
            frm.OnlyDisplayInform = true;
            frm.ShowDialog();
        }

        private void btnConfigMotion_Click(object sender, EventArgs e)
        {
            Bitmap currentVideoFrame = currentCamera.GetCurrentVideoFrame();
            if (currentVideoFrame != null)
            {
                MotionRegionsForm form = new MotionRegionsForm();
                form.VideoFrame = currentVideoFrame;
                form.MotionRectangles = currentCamera.GetMotionRectangles();

                // show the dialog
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    Rectangle[] rects = form.MotionRectangles;

                    if (rects.Length == 0)
                        rects = null;
                    currentCamera.MotionRegions = currentCamera.GetMotionRegions(rects);

                    CameraSetupService.SaveCameraConfigFile();
                    CameraSetupService.LoadCameraConfigFile();
                }
            }
        }

        private void numMotionDetectionInterval_ValueChanged(object sender, EventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void numMotionDetectionInterval_MouseDown(object sender, MouseEventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void cbxCaptureMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            gbxMotionSetting.Enabled = cbxCaptureMode.SelectedIndex == 1;
        }

        private void chkDisplayRecognitionRegion_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            panelLeaveConfig.Visible = chkRoiViTri.Checked;
            btnSaveImageSetting.Enabled = true;
        }

    }
}
