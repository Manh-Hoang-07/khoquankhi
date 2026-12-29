using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Forms.Reports.Common;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Tracing;
using STM_AnNinh.Forms.Tracing;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class ThongTinChiTietCanhBao : Form
    {
        public Int64 IDEvent = -1;
        public string fileAnhAI = "";
        public string tblTenBang = "";
        public DateTime dtEvent = DateTime.Now;
        //0-Khuôn mặt
        //1-Cảnh báo đánh nhau
        //2-Người xâm nhập vùng cấm
        //3-Cảnh báo đám đông
        //4-Cảnh báo vũ khí
        //5-Cảnh báo ngã
        //6-Cảnh báo khói cháy
        //7-Cảnh báo camera bị che
        public int loaiBaoCao = 0;//
        string imageFile = "";
        string fileAnhGoc = "";
        string tenCam = "";
        int pointCode;   // mã điểm giám sát của sự kiện, để tìm file ghi hình trên VMS
        int cameraId;    // camera đã sinh sự kiện, để lấy đúng video khi nhiều camera chung địa điểm

        /// <summary>false khi mở từ màn hình hành trình: không truy vết lồng nhau.</summary>
        public bool AllowTrace = true;

        public ThongTinChiTietCanhBao()
        {
            InitializeComponent();
            ApplyLanguage();
            Disposed += (s, e) => DisposeImages();
            Shown += (s, e) => shown = true;
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Security event";
            btnVmsVideo.Text = "VMS video";
            btnAlertVideo.Text = "Alert video";
            btnTrace.Text = "Trace";
            btnXacNhanXuLy.Text = "Confirm";
            btnCopyAnh.Text = "Save image";
            lblThoiGianKey.Text = "Time";
            lblMaDoiTuongKey.Text = "ID code";
            lblDonViKey.Text = "Department";
            lblGpsKey.Text = "GPS";
            lblTrangThaiKey.Text = "Status";
            lblNoteKey.Text = "Note";
        }

        #region Cảnh báo vừa phát hiện (mở từ thẻ hoặc popup)

        int secondsLeft;
        int loadVersion;
        bool shown;   // cửa sổ đã hiện hẳn; trước đó CanFocus chưa có nghĩa
        KetQuaObjectAI liveAlert;   // cảnh báo vừa phát hiện; null khi mở từ báo cáo
        string shownImage;          // ảnh đang hiện hoặc đang đọc

        /// <summary>Màn chi tiết như mở từ báo cáo, cho sự kiện vừa phát hiện.
        /// null khi sự kiện đó không được lưu thành bản ghi (vd. người rời vị trí).</summary>
        internal static ThongTinChiTietCanhBao ForLiveEvent(KetQuaObjectAI alert)
        {
            int type = DetailTypeOf(alert);
            if (type < 0) return null;
            var form = new ThongTinChiTietCanhBao();
            form.SetEvent(alert, type);
            return form;
        }

        internal static bool HasDetail(KetQuaObjectAI alert) { return DetailTypeOf(alert) >= 0; }

        static int DetailTypeOf(KetQuaObjectAI alert)
        {
            if (alert == null || alert.IdEvent <= 0) return -1;
            switch (alert.LoaiBaoCao)
            {
                case "danh_nhau": return 2;
                case "vung_cam": return 3;
                case "dam_dong": return 4;
                case "vu_khi": return 5;
                case "nga": return 6;
                case "khoi_chay": return 7;
                case "cam_che": return 8;
                default: return -1;
            }
        }

        void SetEvent(KetQuaObjectAI alert, int type)
        {
            liveAlert = alert;
            IDEvent = alert.IdEvent;
            tblTenBang = EventTables.Events;
            loaiBaoCao = type;
            dtEvent = alert.EventDateTime;
        }

        /// <summary>Đổi popup đang mở sang sự kiện mới hơn; false khi sự kiện đó không có màn này.</summary>
        internal bool TryShowEvent(KetQuaObjectAI alert)
        {
            int type = DetailTypeOf(alert);
            if (type < 0) return false;
            SetEvent(alert, type);
            LoadEvent();
            return true;
        }

        /// <summary>Số giây popup tự đóng; chỉ gán khi mở làm popup cảnh báo.</summary>
        public int CountDemNguoc
        {
            set
            {
                secondsLeft = value;
                lblCountdown.Text = secondsLeft.ToString();
                lblCountdown.Visible = true;
                timerAutoClose.Start();
            }
        }

        /// <summary>Popup còn đang tự đếm ngược, người dùng chưa thao tác gì: được thay bằng sự kiện mới hơn.</summary>
        internal bool CanReplace { get { return timerAutoClose.Enabled; } }

        /// <summary>Người dùng đã thao tác thì popup ở lại đến khi họ tự đóng.</summary>
        void StopAutoClose()
        {
            timerAutoClose.Stop();
            lblCountdown.Visible = false;
        }

        private void timerAutoClose_Tick(object sender, EventArgs e)
        {
            // đang mở cửa sổ con (bản đồ, video, xác nhận...) thì popup bị khóa: người dùng đang xem, không tự đóng
            if (shown && !CanFocus) { StopAutoClose(); return; }
            if (--secondsLeft > 0) lblCountdown.Text = secondsLeft.ToString();
            else Close();
        }

        #endregion

        private async void btnTrace_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            long eventId = IDEvent;
            await frmTraceRange.OpenTrace(this, btnTrace, dtEvent, lblTen.Text, (from, to) => TraceService.FindPerson(eventId, from, to));
        }

        private void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            LoadEvent();
        }

        async void LoadEvent()
        {
            int version = ++loadVersion;
            try
            {
                if (version > 1) ClearValues();
                ShowHeader();
                // cảnh báo vừa phát hiện đã mang sẵn thông tin: hiện ngay, không đợi cơ sở dữ liệu
                Task alertImages = liveAlert != null ? ShowAlert(liveAlert, version) : Task.CompletedTask;

                string tableName = tblTenBang;
                long eventId = IDEvent;
                DataTable table = await Task.Run(() => AppState.Database.Try(() => AppState.configs.Repo.Events.GetTableById(tableName, eventId), (DataTable)null));
                if (IsDisposed || version != loadVersion) return;
                await ShowData(table != null && table.Rows.Count > 0 ? table.Rows[0] : null, version);
                await alertImages;
                // Bản đồ hiện sau khi phần còn lại xong, không chặn luồng giao diện lúc form vừa mở.
                // ShowData đã đọc được dòng thì pendingMap đã có tọa độ DB; không có dòng thì dùng tọa độ liveAlert
                if (pendingMap != null)
                {
                    try { BeginInvoke(new Action(HienBanDo)); }
                    catch (ObjectDisposedException) { pendingMap = null; }
                    catch (InvalidOperationException) { pendingMap = null; }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinDoiTuong_Load", ex);
            }
        }

        /// <summary>Tiêu đề và tên loại sự kiện theo <see cref="loaiBaoCao"/>.</summary>
        void ShowHeader()
        {
            if (loaiBaoCao == 0) lblTieuDe.Text = ReportText.T("Sự kiện khuôn mặt", "Face event");
            else if (loaiBaoCao == 1) lblTieuDe.Text = ReportText.T("Sự kiện biển số", "License plate event");
            else if (loaiBaoCao >= 9) lblTieuDe.Text = ReportText.T("Sự kiện phương tiện", "Vehicle event");
            else lblTieuDe.Text = ReportText.T("Sự kiện an ninh", "Security event");

            switch (loaiBaoCao)
            {
                case 1: lblTen.Text = ReportText.T("Biển số", "License plate"); break;
                case 2: lblTen.Text = ReportText.T("Đánh nhau", "Fight"); break;
                case 3: lblTen.Text = ReportText.T("Xâm nhập vùng cấm", "Restricted area"); break;
                case 4: lblTen.Text = ReportText.T("Đám đông", "Crowd"); break;
                case 5: lblTen.Text = ReportText.T("Vũ khí", "Weapon"); break;
                case 6: lblTen.Text = ReportText.T("Ngã", "Fall"); break;
                case 7: lblTen.Text = ReportText.T("Khói cháy", "Fire / smoke"); break;
                case 8: lblTen.Text = ReportText.T("Camera bị che", "Covered camera"); break;
                case 9: lblTen.Text = ReportText.T("Tai nạn", "Accident"); break;
                case 10: lblTen.Text = ReportText.T("Xe không biển số", "Vehicle without plate"); break;
                case 11: lblTen.Text = ReportText.T("Xe quá khổ", "Over-sized vehicle"); break;
                default: lblTen.Text = "—"; break;
            }
        }

        /// <summary>Đổ thông tin đi kèm cảnh báo lên form, trong lúc đọc dòng sự kiện (hoặc khi không đọc được).
        /// Bản đồ không hiện ở đây: ShowLocation tạo ChromiumWebBrowser / GMap trên luồng giao diện và
        /// khóa video ô camera ~500 ms. Bản đồ chỉ hiện sau khi LoadEvent xong (HienBanDoSauDoc).</summary>
        Task ShowAlert(KetQuaObjectAI alert, int version)
        {
            ShowFields(false);
            tenCam = alert.TenCam ?? "";
            lblCamera.Text = Or(tenCam);
            lblThoiGian.Text = alert.EventDateTime.ToString("dd/MM/yyyy  HH:mm:ss");
            lblGps.Text = Or(EventItem.FormatGps(alert.ViDo, alert.KinhDo));
            pendingMap = (version, alert.ViDo, alert.KinhDo);
            AppendContent(alert.LoiViPham);
            imageFile = fileAnhGoc = alert.FileAnh ?? "";
            pointCode = alert.MaSoDiemGS;
            cameraId = alert.IndexCam;
            ShowVideoButtons();
            return ShowImages(version);
        }

        /// <summary>Ô và ảnh có ở loại sự kiện này.</summary>
        void ShowFields(bool face)
        {
            // mã, đơn vị chỉ có ở sự kiện khuôn mặt
            icoMaDoiTuong.Visible = lblMaDoiTuongKey.Visible = lblMaDoiTuong.Visible = face;
            icoDonVi.Visible = lblDonViKey.Visible = lblDonVi.Visible = face;
            // cảnh báo khói cháy, biển số không có ảnh cắt đối tượng
            ShowCrop(HasCropImage);
        }

        bool HasCropImage { get { return loaiBaoCao != 7 && loaiBaoCao != 1; } }

        /// <summary>Vũ khí, khói cháy: ghi thêm loại phát hiện sau tên cảnh báo.</summary>
        void AppendContent(string alertContent)
        {
            if (loaiBaoCao != 5 && loaiBaoCao != 7) return;
            string content = EventItem.AlertContentName(alertContent ?? "");
            if (content != "") lblTen.Text += " - " + content;
        }

        void ShowVideoButtons()
        {
            // chỉ cảnh báo AI (2..8); khuôn mặt (0), biển số (1, 9..11) không có nút. Video cảnh báo: chỉ loại có tự ghi (4..7: đám đông, vũ khí, ngã, khói cháy)
            bool canViewVideo = AccessManager.Can("video.view");
            btnVmsVideo.Visible = canViewVideo && loaiBaoCao >= 2 && loaiBaoCao <= 8;
            btnAlertVideo.Visible = canViewVideo && imageFile != "" && loaiBaoCao >= 4 && loaiBaoCao <= 7;
        }

        async Task ShowImages(int version)
        {
            if (imageFile == "") { ShowCrop(false); return; }
            if (imageFile == shownImage) return;

            string path = shownImage = imageFile;
            Image full = await Task.Run(() => ReportImages.LoadPreferLocal(path));
            // đã đóng, hoặc đã chuyển sang sự kiện khác trong lúc đọc ảnh
            if (IsDisposed || version != loadVersion) { full?.Dispose(); return; }
            // picAnhToanCanh / picDoiTuong là ZoomPictureBox (Control riêng), không phải PictureBox:
            // setter chỉ lưu Image rồi Fit(), không ném ArgumentException như PictureBox.InstallNewImage.
            // Chỉ gán khi ảnh hợp lệ để không vẽ ảnh đã Dispose.
            try
            {
                if (full != null && !ImageService.IsDisposed(full)) picAnhToanCanh.Image = full;
            }
            catch (Exception ex) { AppLog.Add(LogType.Warning, LogModule.UI, "Khong gan duoc anh toan canh", ex); }

            if (!HasCropImage) return;
            Image crop = await Task.Run(() => ReportImages.LoadPreferLocal(path + ".jpg"));
            if (IsDisposed || version != loadVersion) { crop?.Dispose(); return; }
            try
            {
                if (crop != null && !ImageService.IsDisposed(crop)) picDoiTuong.Image = crop;
            }
            catch (Exception ex) { AppLog.Add(LogType.Warning, LogModule.UI, "Khong gan duoc anh doi tuong", ex); }
            ShowCrop(crop != null);
        }

        /// <summary>Đổ dòng sự kiện lên form; không đọc được dòng thì giữ những gì đang hiện.</summary>
        async Task ShowData(DataRow row, int version)
        {
            bool face = loaiBaoCao == 0;
            if (liveAlert == null) ShowFields(face);
            if (row == null) return;
            ShowHeader();   // tên loại về mặc định trước khi ghi thêm từ dòng sự kiện

            DateTime time = Convert.ToDateTime(row["event_time"]);
            tenCam = Text_(row, "camera_name");
            lblCamera.Text = Or(tenCam);
            lblThoiGian.Text = time.ToString("dd/MM/yyyy  HH:mm:ss");
            dtEvent = time;

            string latitude = Text_(row, "latitude"), longitude = Text_(row, "longitude");
            lblGps.Text = Or(EventItem.FormatGps(latitude, longitude));
            // Bản đồ hiện sau khi LoadEvent xong, không chặn luồng giao diện lúc form vừa mở
            pendingMap = (version, latitude, longitude);

            lblTrangThai.Text = EventItem.ReviewStatusName(row.Table.Columns.Contains("review_status") ? row["review_status"] : null, Text_(row, "reviewer"));
            string note = Text_(row, "review_note");
            lblNote.Text = Or(note != "" ? note : Text_(row, "note"));

            if (face)
            {
                bool matched = row.Table.Columns.Contains("is_match_success") && row["is_match_success"] != DBNull.Value && Convert.ToBoolean(row["is_match_success"]);
                string name = Text_(row, "employee_name");
                lblTen.Text = matched && name != "" ? name : ReportText.T("Người lạ", "Unknown");
                lblMaDoiTuong.Text = Or(matched ? Text_(row, "employee_code") : "");
                lblDonVi.Text = Or(matched ? Text_(row, "department") : "");
                btnTrace.Visible = AllowTrace && matched && AccessManager.Can("event_report.view");
            }
            else if (loaiBaoCao == 5 || loaiBaoCao == 7)
                AppendContent(Text_(row, "alert_content"));
            else if (loaiBaoCao >= 9 && Text_(row, "plate_number") != "")
                lblTen.Text += " - " + Text_(row, "plate_number");

            imageFile = Text_(row, loaiBaoCao >= 9 ? "VehicleImagePath" : "image_file");
            fileAnhGoc = imageFile;
            int.TryParse(Text_(row, "point_code"), out pointCode);
            int.TryParse(Text_(row, "camera_index"), out cameraId);
            ShowVideoButtons();
            await ShowImages(version);
        }

        /// <summary>Hàng ảnh đối tượng cao theo tỉ lệ ảnh (như thẻ biển số); không có ảnh cắt thì ẩn hàng.</summary>
        void ShowCrop(bool visible)
        {
            picDoiTuong.Visible = visible;
            Image img = picDoiTuong.Image;
            int width = cardObject.Width - cardObject.Padding.Horizontal - picDoiTuong.Margin.Horizontal;
            int height = img == null || img.Width == 0 ? 180 : width * img.Height / img.Width;
            cardObject.RowStyles[0].Height = visible ? Math.Max(80, Math.Min(200, height)) + picDoiTuong.Margin.Vertical : 0;
        }

        // Tọa độ bản đồ chờ hiện sau khi LoadEvent xong (ShowLocation tạo ChromiumWebBrowser / GMap trên luồng giao diện)
        (int version, string lat, string lng)? pendingMap;

        void HienBanDo()
        {
            if (IsDisposed || !IsHandleCreated || pendingMap == null) return;
            var p = pendingMap.Value;
            pendingMap = null;
            if (p.version != loadVersion) return;
            if (mapCard.ShowLocation(p.lat, p.lng)) GrowForMap();
        }

        /// <summary>Có bản đồ thì cửa sổ cao thêm để cột bên trái không bị che (không vượt quá màn hình).</summary>
        void GrowForMap()
        {
            const int heightWithMap = 930;
            int height = Math.Min(heightWithMap, Screen.FromControl(this).WorkingArea.Height);
            if (WindowState != FormWindowState.Normal || Height >= height) return;
            Height = height;
            if (Visible) CenterToScreen();
        }

        /// <summary>Xóa nội dung sự kiện trước khi popup chuyển sang sự kiện khác.</summary>
        void ClearValues()
        {
            DisposeImages();
            lblCamera.Text = lblThoiGian.Text = lblGps.Text = lblTrangThai.Text = lblNote.Text = "—";
            btnVmsVideo.Visible = btnAlertVideo.Visible = false;
            tenCam = imageFile = fileAnhGoc = "";
            shownImage = null;
            pointCode = 0;
            cameraId = 0;
        }

        static string Text_(DataRow row, string column) { return row.Table.Columns.Contains(column) ? Convert.ToString(row[column]) : ""; }

        static string Or(string value) { return string.IsNullOrWhiteSpace(value) ? "—" : value; }

        void DisposeImages()
        {
            picAnhToanCanh.Image?.Dispose();
            picAnhToanCanh.Image = null;
            picDoiTuong.Image?.Dispose();
            picDoiTuong.Image = null;
        }

        /// <summary>Bấm ảnh đối tượng: xem lớn ảnh sự kiện / ảnh đối tượng.</summary>
        private void picDoiTuong_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            if (string.IsNullOrEmpty(imageFile)) return;
            var images = new[]
            {
                new KeyValuePair<string, string>(ReportText.T("Ảnh sự kiện", "Event image"), imageFile),
                new KeyValuePair<string, string>(ReportText.T("Ảnh đối tượng", "Object"), imageFile + ".jpg"),
            };
            using (var frm = new ImageViewerForm(lblTen.Text + " - " + tenCam + " - " + lblThoiGian.Text, images)) frm.ShowDialog(this);
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            try
            {
                Bitmap bmp = picAnhToanCanh.Image as Bitmap;
                if (bmp == null) return;
                saveFileDialog1.FileName = fileAnhGoc.Substring(fileAnhGoc.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    ImageService.SaveImage(bmp, saveFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnCopyAnh_Click", ex);
            }
        }


        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            btnVmsVideo.Enabled = false;
            try
            {
                var item = new EventItem { Kind = SourceKind.Ai, PointCode = pointCode, CameraId = cameraId, CameraName = tenCam, Time = dtEvent };
                await STM_AnNinh.Core.Video.EventVideoPlayer.PlayAsync(this, item);
            }
            finally { btnVmsVideo.Enabled = true; }
        }

        private async void btnAlertVideo_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            btnAlertVideo.Enabled = false;
            try { await STM_AnNinh.Core.Video.AlertVideoPlayer.PlayAsync(this, imageFile); }
            finally { btnAlertVideo.Enabled = true; }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            try
            {
                if (AccessManager.currentUser.Has("event_report.update"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        Int64 idFaceEvent = IDEvent;
                        string bangEvent = tblTenBang;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        string reviewer = AccessManager.currentUser.Name;
                        bool isSkip = frm.LyDo == lido;
                        string reviewNote = frm.LyDo;
                        AppState.Database.Try(() => { AppState.configs.Repo.Events.SetReview(bangEvent, idFaceEvent, isSkip ? 2 : 1, reviewer, isSkip ? null : reviewNote); return true; });

                        AppState.configs.thongTinObjectKhongHienThi.idEvent = IDEvent;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 3;
                        if (loaiBaoCao == 1)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
                        }
                        else if (loaiBaoCao == 2)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "DanhNhau";
                        }
                        else if (loaiBaoCao == 3)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "VungCam";
                        }
                        else if (loaiBaoCao == 4)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "DamDong";
                        }
                        else if (loaiBaoCao == 5)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "VuKhi";
                        }
                        else if (loaiBaoCao == 6)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "Nga";
                        }
                        else if (loaiBaoCao == 7)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhoiChay";
                        }
                        else if (loaiBaoCao == 8)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "CamChe";
                        }
                        else if (loaiBaoCao == 9)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "TaiNan";
                        }
                        else if (loaiBaoCao == 10)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhongBienSo";
                        }
                        else if (loaiBaoCao == 11)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "QuaKho";
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXacNhanXuLy_Click", ex);
            }
            this.Close();
        }
    }
}
