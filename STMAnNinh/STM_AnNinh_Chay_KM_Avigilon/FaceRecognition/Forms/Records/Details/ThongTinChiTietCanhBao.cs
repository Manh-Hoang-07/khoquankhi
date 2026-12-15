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
        string recodingPath = "";

        /// <summary>false khi mở từ màn hình hành trình: không truy vết lồng nhau.</summary>
        public bool AllowTrace = true;

        public ThongTinChiTietCanhBao()
        {
            InitializeComponent();
            ApplyLanguage();
            Disposed += (s, e) => DisposeImages();
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Security event";
            btnVideo.Text = "Video";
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

        private async void btnTrace_Click(object sender, EventArgs e)
        {
            long eventId = IDEvent;
            await frmTraceRange.OpenTrace(this, btnTrace, dtEvent, lblTen.Text, (from, to) => TraceService.FindPerson(eventId, from, to));
        }

        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {
                ShowHeader();
                DataTable table = AppState.Database.Try(() => AppState.configs.Repo.Events.GetTableById(tblTenBang, IDEvent), (DataTable)null);
                if (table != null && table.Rows.Count > 0)
                    await ShowData(table.Rows[0]);
                else
                    await ShowData(null);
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

        /// <summary>Đổ dòng sự kiện lên form; không đọc được dòng thì các ô để "—".</summary>
        async Task ShowData(DataRow row)
        {
            bool face = loaiBaoCao == 0;
            // mã, đơn vị chỉ có ở sự kiện khuôn mặt
            icoMaDoiTuong.Visible = lblMaDoiTuongKey.Visible = lblMaDoiTuong.Visible = face;
            icoDonVi.Visible = lblDonViKey.Visible = lblDonVi.Visible = face;

            // cảnh báo khói cháy, biển số không có ảnh cắt đối tượng
            bool hasCrop = loaiBaoCao != 7 && loaiBaoCao != 1;
            ShowCrop(hasCrop);
            if (row == null) return;

            DateTime time = Convert.ToDateTime(row["event_time"]);
            tenCam = Text_(row, "camera_name");
            lblCamera.Text = Or(tenCam);
            lblThoiGian.Text = time.ToString("dd/MM/yyyy  HH:mm:ss");
            dtEvent = time;

            string latitude = Text_(row, "latitude"), longitude = Text_(row, "longitude");
            lblGps.Text = Or(EventItem.FormatGps(latitude, longitude));
            if (mapCard.ShowLocation(latitude, longitude)) GrowForMap();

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
            {
                string content = EventItem.AlertContentName(Text_(row, "alert_content"));
                if (content != "") lblTen.Text += " - " + content;
            }
            else if (loaiBaoCao >= 9 && Text_(row, "plate_number") != "")
                lblTen.Text += " - " + Text_(row, "plate_number");

            imageFile = Text_(row, loaiBaoCao >= 9 ? "VehicleImagePath" : "image_file");
            fileAnhGoc = imageFile;
            recodingPath = imageFile + ".mp4";
            // chỉ cảnh báo AI (2..8: đánh nhau, vùng cấm, đám đông, vũ khí, ngã, khói cháy, che camera); khuôn mặt (0), biển số (1, 9..11) không có nút
            btnVideo.Visible = imageFile != "" && loaiBaoCao >= 2 && loaiBaoCao <= 8 && AccessManager.Can("video.view");
            if (imageFile == "") { ShowCrop(false); return; }

            string path = imageFile;
            Image full = await Task.Run(() => ReportImages.LoadPreferLocal(path));
            if (IsDisposed) { full?.Dispose(); return; }
            picAnhToanCanh.Image = full;

            if (!hasCrop) return;
            Image crop = await Task.Run(() => ReportImages.LoadPreferLocal(path + ".jpg"));
            if (IsDisposed) { crop?.Dispose(); return; }
            picDoiTuong.Image = crop;
            ShowCrop(crop != null);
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

        /// <summary>Có bản đồ thì cửa sổ cao thêm để cột bên trái không bị che (không vượt quá màn hình).</summary>
        void GrowForMap()
        {
            const int heightWithMap = 930;
            int height = Math.Min(heightWithMap, Screen.FromControl(this).WorkingArea.Height);
            if (WindowState != FormWindowState.Normal || Height >= height) return;
            Height = height;
            if (Visible) CenterToScreen();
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


        /// <summary>Mở video đoạn cảnh báo (file .mp4 cạnh ảnh) bằng trình phát mặc định; file trên máy xử lý khác thì mở qua web của máy đó (cổng 85).</summary>
        private async void btnVideo_Click(object sender, EventArgs e)
        {
            string noVideo = StaticPool.language != "en-US" ? "Chưa có video cho cảnh báo này." : "There is no video for this alert.";
            btnVideo.Enabled = false;
            try
            {
                string target = STM_AnNinh.Core.Reports.ReportImages.Locate(recodingPath);
                bool ok;
                if (target.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    ok = await System.Threading.Tasks.Task.Run(() => UrlExists(target));
                else
                    ok = System.IO.File.Exists(target);
                if (!ok)
                {
                    MessageBox.Show(this, noVideo + Environment.NewLine + Environment.NewLine + target, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnVideo.Enabled = true;
            }
        }

        static bool UrlExists(string url)
        {
            try
            {
                var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                req.Method = "HEAD";
                req.Timeout = 5000;
                using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
                    return resp.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception) { return false; }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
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
