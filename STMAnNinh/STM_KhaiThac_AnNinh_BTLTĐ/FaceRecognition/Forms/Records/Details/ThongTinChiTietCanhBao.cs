using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using STM_KhaiThac_AnNinh.Forms.Reports.Common;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;

namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    public partial class ThongTinChiTietCanhBao : Form
    {
        public ThongTinChiTietCanhBao()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền
            Disposed += (s, e) => DisposeImages();
        }

        /// <summary>Màn chi tiết như mở từ báo cáo, cho sự kiện vừa phát hiện.
        /// null khi loại đó không được lưu thành bản ghi (vd. người rời vị trí).</summary>
        internal static ThongTinChiTietCanhBao ForLiveEvent(Models.AI.KetQuaObjectAI alert)
        {
            if (alert == null || alert.IdEvent <= 0) return null;
            int type;
            string table;
            switch (alert.LoaiBaoCao)
            {
                case "danh_nhau": type = 2; table = EventTables.Fight; break;
                case "vung_cam": type = 3; table = EventTables.RestrictedArea; break;
                case "dam_dong": type = 4; table = EventTables.Crowd; break;
                case "vu_khi": type = 5; table = EventTables.Weapon; break;
                case "nga": type = 6; table = EventTables.Fall; break;
                case "khoi_chay": type = 7; table = EventTables.FireSmoke; break;
                case "cam_che": type = 8; table = EventTables.CameraTamper; break;
                default: return null;
            }
            return new ThongTinChiTietCanhBao { IDEvent = alert.IdEvent, tblTenBang = table, loaiBaoCao = type, dtEvent = alert.EventDateTime };
        }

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
        int siteCode;          // điểm giám sát, camera và thời điểm của sự kiện, để tìm file ghi hình
        int cameraId;
        DateTime eventTime;

        private async void btnAlertVideo_Click(object sender, EventArgs e)
        {
            btnAlertVideo.Enabled = false;
            try { await AlertVideoPlayer.PlayAsync(this, imageFile, ipMayXuLy); }
            finally { btnAlertVideo.Enabled = true; }
        }

        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            await VideoPlayback.XemVideoSuKien(siteCode, tenCam, eventTime, cameraId);
        }

        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {
                ShowHeader();
                DataTable table = null;
                try { table = AppState.configs.Repo.Reports.Event(EventTables.FromLegacy(tblTenBang), IDEvent); }
                catch (ArgumentException) { /* không xác định được bảng sự kiện: bỏ qua */ }
                await ShowData(table != null && table.Rows.Count > 0 ? table.Rows[0] : null);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinDoiTuong_Load", ex);
            }
        }

        /// <summary>Tiêu đề và tên loại sự kiện theo <see cref="loaiBaoCao"/>.</summary>
        void ShowHeader()
        {
            if (loaiBaoCao == 0) lblTieuDe.Text = Lang.T("Sự kiện khuôn mặt");
            else if (loaiBaoCao == 1) lblTieuDe.Text = Lang.T("Sự kiện biển số");
            else if (loaiBaoCao >= 9) lblTieuDe.Text = Lang.T("Sự kiện phương tiện");
            else lblTieuDe.Text = Lang.T("Sự kiện an ninh");

            switch (loaiBaoCao)
            {
                case 1: lblTen.Text = Lang.T("Biển số"); break;
                case 2: lblTen.Text = Lang.T("Đánh nhau"); break;
                case 3: lblTen.Text = Lang.T("Xâm nhập vùng cấm"); break;
                case 4: lblTen.Text = Lang.T("Đám đông"); break;
                case 5: lblTen.Text = Lang.T("Vũ khí"); break;
                case 6: lblTen.Text = Lang.T("Ngã"); break;
                case 7: lblTen.Text = Lang.T("Khói cháy"); break;
                case 8: lblTen.Text = Lang.T("Camera bị che"); break;
                case 9: lblTen.Text = Lang.T("Tai nạn"); break;
                case 10: lblTen.Text = Lang.T("Xe không biển số"); break;
                case 11: lblTen.Text = Lang.T("Xe quá khổ"); break;
                default: lblTen.Text = "—"; break;
            }
        }

        /// <summary>Đổ dòng sự kiện lên form; không đọc được dòng thì các ô để "—".</summary>
        async Task ShowData(DataRow row)
        {
            bool face = loaiBaoCao == 0;
            // mã, đơn vị chỉ có ở sự kiện khuôn mặt; biển số chỉ có ở sự kiện phương tiện
            icoMaDoiTuong.Visible = lblKey_lblMaDoiTuong.Visible = lblMaDoiTuong.Visible = face;
            icoDonVi.Visible = lblKey_lblDonVi.Visible = lblDonVi.Visible = face;
            icoBienSo.Visible = lblKey_lblBienSo.Visible = lblBienSo.Visible = loaiBaoCao >= 9;

            ShowCrop();
            if (row == null) return;

            DateTime dtTime = Convert.ToDateTime(row["EventDateTime"]);
            string vitri = Value(row, face ? "TenCam" : "ViTri");
            lblCamera.Text = Or(vitri);
            lblNgayGio.Text = dtTime.ToString("dd/MM/yyyy  HH:mm:ss");

            string viDo = Value(row, "ViDo"), kinhDo = Value(row, "KinhDo");
            lblGps.Text = Or(Gps(viDo, kinhDo));
            mapCard.ShowLocation(viDo, kinhDo);
            lblTrangThai.Text = ReviewStatus(Value(row, "TrangThaiKiemDuyet"), Value(row, "NguoiKiemDuyet"));
            string note = Value(row, "GhiChuKiemDuyet");
            lblNote.Text = Or(note != "" ? note : Value(row, "GhiChu"));

            if (int.TryParse(Value(row, "MaSoDiemGS"), out siteCode))
            {
                tenCam = vitri;
                int.TryParse(Value(row, "indexCamera"), out cameraId);
                eventTime = dtTime;
                btnVmsVideo.Enabled = true;
            }

            if (face)
            {
                bool matched;
                bool.TryParse(Value(row, "IsDoiChieuThanhCong"), out matched);
                string name = Value(row, "TenNhanVien");
                lblTen.Text = matched && name != "" ? name : Lang.T("Người lạ");
                lblMaDoiTuong.Text = Or(matched ? Value(row, "MaSoNhanVien") : "");
                lblDonVi.Text = Or(matched ? Value(row, "PhongBan") : "");
            }
            else if (loaiBaoCao == 5 || loaiBaoCao == 7)
            {
                string content = Value(row, "NoiDungCanhBao");
                if (content == "sung") lblTen.Text += " - " + Lang.T("Súng");
                else if (content == "dao") lblTen.Text += " - Dao";
                else if (content == "smoke") lblTen.Text = Lang.T("Khói");
                else if (content == "fire") lblTen.Text = Lang.T("Cháy");
            }
            if (loaiBaoCao >= 9) lblBienSo.Text = Or(Value(row, "PlateNumber"));

            imageFile = Value(row, loaiBaoCao >= 9 ? "VehicleImagePath" : "FileAnh");
            fileAnhGoc = imageFile;
            ipMayXuLy = Value(row, "IPMayXuLy");
            // chỉ loại có tự ghi video (4..7: đám đông, vũ khí, ngã, khói cháy)
            btnAlertVideo.Visible = PermissionGuard.Has(PermissionGuard.VideoView) && imageFile != "" && loaiBaoCao >= 4 && loaiBaoCao <= 7;
            await ImageService.hienAnh(imageFile, picAnhDoiTuong, ipMayXuLy);
            if (IsDisposed) return;

            // cảnh báo khói cháy, biển số không có ảnh cắt đối tượng
            if (imageFile == "" || loaiBaoCao == 7 || loaiBaoCao == 1) return;
            await ImageService.hienAnh(imageFile + ".jpg", picMatDoiTuong0, ipMayXuLy);
            if (!IsDisposed) ShowCrop();
        }

        /// <summary>Hàng ảnh đối tượng cao theo tỉ lệ ảnh (như thẻ biển số); chưa có ảnh cắt thì ẩn hàng.</summary>
        void ShowCrop()
        {
            Image img = picMatDoiTuong0.Image;
            bool visible = img != null && img.Width > 0;
            picMatDoiTuong0.Visible = visible;
            int width = cardImages.Width - cardImages.Padding.Horizontal - picMatDoiTuong0.Margin.Horizontal;
            cardImages.RowStyles[0].Height = visible ? Math.Max(80, Math.Min(200, width * img.Height / img.Width)) + picMatDoiTuong0.Margin.Vertical : 0;
        }

        static string Value(DataRow row, string column) { return row.Table.Columns.Contains(column) ? Convert.ToString(row[column]) : ""; }

        static string Or(string value) { return string.IsNullOrWhiteSpace(value) ? "—" : value; }

        /// <summary>"vĩ độ, kinh độ"; rỗng khi thiếu hoặc bằng 0 (camera chưa gắn tọa độ).</summary>
        static string Gps(string viDo, string kinhDo)
        {
            double a, b;
            if (!double.TryParse((viDo ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out a)) return "";
            if (!double.TryParse((kinhDo ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out b)) return "";
            if (a == 0 && b == 0) return "";
            return a.ToString("0.######", CultureInfo.InvariantCulture) + ", " + b.ToString("0.######", CultureInfo.InvariantCulture);
        }

        /// <summary>Trạng thái kiểm duyệt: 1 = đã xử lý, 2 = bỏ qua, còn lại chưa xử lý.</summary>
        static string ReviewStatus(string status, string reviewer)
        {
            if (status != "1" && status != "2") return Lang.T("Chưa xử lý");
            string text = Lang.T(status == "1" ? "Đã xử lý" : "Bỏ qua");
            return string.IsNullOrEmpty(reviewer) ? text : text + " - " + reviewer;
        }

        void DisposeImages()
        {
            picAnhDoiTuong.Image?.Dispose();
            picAnhDoiTuong.Image = null;
            picMatDoiTuong0.Image?.Dispose();
            picMatDoiTuong0.Image = null;
        }

        /// <summary>Bấm ảnh đối tượng: xem lớn.</summary>
        private void picMatDoiTuong0_Click(object sender, EventArgs e)
        {
            ImageViewerForm.Show(this, lblTen.Text + " - " + lblCamera.Text + " - " + lblNgayGio.Text, picMatDoiTuong0.Image);
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap bmp = (Bitmap)picAnhDoiTuong.Image;
                saveFileDialog1.FileName = fileAnhGoc.Substring(fileAnhGoc.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    ImageService.SaveImage(bmp, copyAdrress);
                }        
            }
            catch (Exception ex)
            {
            }
        }

        string ipMayXuLy = "";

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
                        string bangEvent = EventTables.FromLegacy(tblTenBang);
                        if (frm.LyDo == Lang.T("Bỏ qua"))
                        {
                            var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name } };
                            if (loaiBaoCao == 9 || loaiBaoCao == 10 || loaiBaoCao == 11)//tai nan, giao thong
                            {
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {

                                }
                            }
                            else
                            {
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {

                                }
                            }
                        }
                        else
                        {
                            var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 1 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name }, { "GhiChuKiemDuyet", frm.LyDo } };
                            if (loaiBaoCao == 9)//tai nan, giao thong
                            {
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {

                                }
                            }
                            else
                            {
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {

                                }
                            }
                        }

                        AppState.configs.thongTinObjectKhongHienThi.idEvent = IDEvent;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 3;
                        if (loaiBaoCao == 1)
                        {
                            lblTieuDe.Text = Lang.T("BIỂN SỐ");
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
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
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
