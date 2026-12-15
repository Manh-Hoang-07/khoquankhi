using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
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
            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                this.WindowState = FormWindowState.Maximized;
            }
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
        string imageFileToanCanh = "";
        string fileAnhGoc = "";
        string maUID = "";
        string currentFileAnhTrungKhop = "";
        string diemDoiChieuHienThi = "";

        string CameraID = "";
        string rtspLink = "";
        string tenCam = "";
        int siteCode;          // điểm giám sát và thời điểm của sự kiện, để tìm file ghi hình
        DateTime eventTime;

        private async void btnVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            await VideoPlayback.XemVideoSuKien(siteCode, tenCam, eventTime);
        }

        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {
                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);

                if (loaiBaoCao == 1)
                {
                    lblTieuDe.Text = Lang.T("BIỂN SỐ");
                }
                else if (loaiBaoCao == 2)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO ĐÁNH NHAU");
                }
                else if (loaiBaoCao == 3)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO NGƯỜI XÂM NHẬP VÙNG CẤM");
                }
                else if (loaiBaoCao == 4)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO ĐÁM ĐÔNG");
                }
                else if (loaiBaoCao == 5)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO VŨ KHÍ");
                }
                else if (loaiBaoCao == 6)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO NGÃ");
                }
                else if (loaiBaoCao == 7)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO KHÓI CHÁY");
                }
                else if (loaiBaoCao == 8)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO CAMERA BỊ CHE");
                }
                else if (loaiBaoCao == 9)
                {
                    lblTieuDe.Text = Lang.T("CẢNH BÁO TAI NẠN");
                }
                else if (loaiBaoCao == 10)
                {
                    lblTieuDe.Text = Lang.T("XE KHÔNG BIỂN SỐ");
                }
                else if (loaiBaoCao == 11)
                {
                    lblTieuDe.Text = Lang.T("XE QUÁ KHỔ");
                }

                // chỉ sự kiện phương tiện (tai nạn, không biển số, quá khổ) mới có dòng biển số
                if (loaiBaoCao < 9)
                {
                    lblKey_lblBienSo.Visible = lblBienSo.Visible = false;
                    cardInfo.RowStyles[2].Height = 0;
                }

                DataTable table = null;
                try { table = AppState.configs.Repo.Reports.Event(EventTables.FromLegacy(tblTenBang), IDEvent); }
                catch (ArgumentException) { /* không xác định được bảng sự kiện: bỏ qua */ }
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            DataRow dtr = table.Rows[0];
                            if (loaiBaoCao == 5 || loaiBaoCao == 7)
                            {
                                string NoiDungCanhBao = dtr["NoiDungCanhBao"].ToString();
                                if (NoiDungCanhBao == "sung")
                                    lblTieuDe.Text += Lang.T(" SÚNG");
                                else if (NoiDungCanhBao == "smoke")
                                    lblTieuDe.Text = Lang.T("CẢNH BÁO KHÓI");
                                else if (NoiDungCanhBao == "fire")
                                    lblTieuDe.Text = Lang.T("CẢNH BÁO CHÁY");
                            }

                            DateTime dtTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            string vitri = dtr["ViTri"].ToString();
                            lblCamera.Text = string.IsNullOrWhiteSpace(vitri) ? "—" : vitri;
                            lblNgayGio.Text = dtTime.ToString("dd/MM/yyyy  HH:mm:ss");
                            if (table.Columns.Contains("ViDo")) mapCard.ShowLocation(dtr["ViDo"].ToString(), dtr["KinhDo"].ToString());
                            if (table.Columns.Contains("MaSoDiemGS") && int.TryParse(dtr["MaSoDiemGS"].ToString(), out siteCode))
                            {
                                tenCam = vitri;
                                eventTime = dtTime;
                                btnVideo.Enabled = true;
                            }

                            if (loaiBaoCao < 9)
                            {
                                imageFile = dtr["FileAnh"].ToString();
                                if (imageFile.Contains("100ID"))
                                {                               
                                    int index_view100id = imageFile.IndexOf("100ID");
                                    string imageFile_crop = imageFile.Substring(index_view100id + 6);
                                    int index_ = imageFile_crop.IndexOf("_");
                                    CameraID = imageFile_crop.Substring(0, index_);

                                }
                            }
                            else if (loaiBaoCao == 9 || loaiBaoCao == 10 || loaiBaoCao == 11)
                            {
                                imageFile = dtr["VehicleImagePath"].ToString();
                                string bienso = dtr["PlateNumber"].ToString();
                                if (bienso != "")
                                    lblBienSo.Text = bienso;
                                if (imageFile.Contains("100ID"))
                                {
                                    //D:\DuLieuAnhBS\2022_Thang_10\01_10_2022\Cam10\110642_384_TN_Cam10_View100ID_999_2_10BBAI.jpgTN0.jpg
                                    int index_view100id = imageFile.IndexOf("100ID");
                                    string imageFile_crop = imageFile.Substring(index_view100id + 6);
                                    int index_ = imageFile_crop.IndexOf("_");
                                    CameraID = imageFile_crop.Substring(0, index_);

                                }

                            }

                            fileAnhGoc = imageFile;
                            ipMayXuLy = dtr["IPMayXuLy"].ToString();
                            recodingPath = imageFile + ".mp4";
                            ImageService.hienAnh(imageFile, picAnhDoiTuong, ipMayXuLy);

                            if (loaiBaoCao == 7 || loaiBaoCao == 1)
                            {
                                picMatDoiTuong0.Image = null;
                            }
                            else
                                await ImageService.hienAnh(imageFile + ".jpg", picMatDoiTuong0, ipMayXuLy);

                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }

                if (picAnhDoiTuong.Image != null)
                {
                    ImageService.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinDoiTuong_Load", ex);
            }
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
        string recodingPath = "";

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
