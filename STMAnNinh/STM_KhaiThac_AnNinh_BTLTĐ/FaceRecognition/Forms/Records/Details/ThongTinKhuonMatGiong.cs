using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;
using STM_KhaiThac_AnNinh.Core.Tracing;
using STM_KhaiThac_AnNinh.Forms.Tracing;

namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    public partial class ThongTinKhuonMatGiong : Form
    {
        public string MaUID = "";
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        /// <summary>false khi mở từ màn hình hành trình: không truy vết lồng nhau.</summary>
        public bool AllowTrace = true;

        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;

            }
        }

        public ThongTinKhuonMatGiong()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền

                    }

        Bitmap bmpAnhGoc = null;
        private void ThongTinKhuonMatGiong_Load(object sender, EventArgs e)
        {
            try
            {
                btnDoiAnhGomNhom.Visible = true;
                if (!AllowTrace) btnTrace.Visible = false;
                lblTieuDe.Text = StaticPool.language != "en-US" ? "KHUÔN MẶT PHÁT HIỆN " : "FACE:  " + $"-{objectKM.TenCam}";
                lblCamera.Text = string.IsNullOrWhiteSpace(objectKM.TenCam) ? "—" : objectKM.TenCam;
                lblNgayGio.Text = objectKM.EventDateTime.ToString("dd/MM/yyyy  HH:mm:ss");
            
                DataTable table = AppState.configs.Repo.Reports.Event(EventTables.Face, objectKM.IdEvent, null, objectKM.EventDateTime);
               
                if (table != null)
                {

                    DataRow dtr = table.Rows[0];

                    objectKM.LoaiBaoCao = "khuon_mat";
                    objectKM.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());

                    objectKM.MaSoDiemGS = Convert.ToInt32(dtr["CameraID"].ToString());

                    objectKM.IsDoiChieuOK = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());

                    objectKM.IdDoiTuong = Convert.ToInt32(dtr["IDNhanVien"].ToString());

                    objectKM.PhongBan = dtr["PhongBan"].ToString();
                    objectKM.ChucVu = dtr["ChucVu"].ToString();

                    objectKM.NamSinh = dtr["NamSinh"].ToString();
                    objectKM.VuViec = dtr["VuViec"].ToString();
                    objectKM.BietDanh = dtr["BietDanh"].ToString();
                    objectKM.DoViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                    objectKM.DiaChi = dtr["DiaChi"].ToString(); ;
                    objectKM.Nhom = dtr["MaKhongMoCua"].ToString();
                    objectKM.GhiChu = dtr["GhiChu"].ToString();

                    objectKM.DiemDoiChieuHienThi = Convert.ToDouble(dtr["DiemDoiChieuHienThi"].ToString());
                    objectKM.NguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["NguongChonTrackbarDoiChieu"].ToString());

                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                    if (AppState.configs.localReport)
                    {
                        objectKM.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                        objectKM.FileAnh = dtr["FileAnh"].ToString();

                        objectKM.PathImageAIObj = dtr["FileAnh"].ToString();
                        objectKM.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                        objectKM.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                        objectKM.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");
                    }
                    else
                    {
                        objectKM.FileAnhTrungKhop = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), ImageService.ipMayCATP);
                        objectKM.FileAnh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                        objectKM.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                        objectKM.PathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        objectKM.PathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                        objectKM.PathAIDacTinhKM = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());

                    }

                    objectKM.FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                    objectKM.FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                    objectKM.FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                    objectKM.FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                    objectKM.ListFaceRecs = dtr["ListRec"].ToString();

                    objectKM.GioiTinh = dtr["GioiTinh"].ToString();
                    objectKM.Tuoi = Convert.ToInt32(dtr["Tuoi"].ToString());
                    objectKM.CamXuc = dtr["CamXuc"].ToString();
                    objectKM.KhauTrang = dtr["KhauTrang"].ToString();
                    objectKM.DeoKinh = dtr["DeoKinh"].ToString();
                    objectKM.RauRia = dtr["RauRia"].ToString();

                    objectKM.IpMayXuLy = dtr["IPMayXuLy"].ToString();

                    objectKM.RecBienSo = new Rectangle(objectKM.FaceRecX, objectKM.FaceRecY, objectKM.FaceRecWidth, objectKM.FaceRecHeight);

                    objectKM.KinhDo = dtr["KinhDo"].ToString();
                    objectKM.ViDo = dtr["ViDo"].ToString();
                    objectKM.MaUID = dtr["MaUID"].ToString();
                    countLapLai = Convert.ToInt32(dtr["CountLapLai"].ToString());
                }
                table.Dispose();

                mapCard.ShowLocation(objectKM.ViDo, objectKM.KinhDo);
                ImageService.LoadAnh(objectKM.PathImageAIObj, picMatDoiTuong);
                ImageService.LoadAnh(objectKM.FileAnhTrungKhop + "KM.jpg", picKhuonMatTemp); ;
                ImageService.LoadAnh(objectKM.PathImageToanCanh, picAnhDoiTuong);

                bmpAnhGoc = new Bitmap(picAnhDoiTuong.Image);

                #region Ve Hinh KM len Anh
                Image image = picAnhDoiTuong.Image;

                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                Pen pen = new Pen(Color.Yellow, 2);

                using (Graphics g = Graphics.FromImage(image))
                {
                    string listRecString = objectKM.ListFaceRecs;
                    List<Rectangle> listRecs = JsonConvert.DeserializeObject<List<Rectangle>>(listRecString);
                    Rectangle[] recs = listRecs.ToArray();
                    g.DrawRectangles(pen, recs);

                    if (listRecs.Count > 1)
                    {
                        string tblTenBang = EventTables.Face;

                        DataTable dt2 = AppState.configs.Repo.Reports.FacesInSameFrame(objectKM.IdEvent, AppState.configs.isTuoiGioiTinh, listRecString);
                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            for (int i = 0; i < dt2.Rows.Count; i++)
                            {
                                DataRow dtr2 = dt2.Rows[i];
                                string hoTen = dtr2["TenNhanVien"].ToString();
                                if (hoTen != "")
                                {
                                    int recx = Convert.ToInt32(dtr2["FaceRecX"].ToString());
                                    int recy = Convert.ToInt32(dtr2["FaceRecY"].ToString());
                                    g.DrawString(hoTen, font, Brushes.Yellow, recx, recy - fontSize);
                                }
                            }
                        }
                    }
                }

                #endregion

                #region Ve Hinh KM len Anh
                Image image2 = picAnhDoiTuong.Image;
                int fontSize2 = 30;
                Font font2 = new Font("Arial", fontSize2, FontStyle.Bold, GraphicsUnit.Pixel);
                Pen pen2 = new Pen(Color.Red, 5);

                using (Graphics g2 = Graphics.FromImage(image2))
                {
                    Rectangle recCurrentFace = new Rectangle(objectKM.FaceRecX, objectKM.FaceRecY, objectKM.FaceRecWidth, objectKM.FaceRecHeight);
                    g2.DrawRectangle(pen2, recCurrentFace);
                    string hoTen = objectKM.TenDoiTuong.ToString();
                    if (hoTen != "")
                    {
                        int recx = objectKM.FaceRecX;
                        int recy = objectKM.FaceRecY;
                        g2.DrawString(hoTen, font2, Brushes.Red, recx, recy - fontSize);
                    }
                }

                #endregion

                txtTenNhanVien.Text = objectKM.TenDoiTuong;
                txtChucVu.Text = objectKM.ChucVu + "";
                txtDiaChi.Text = objectKM.DiaChi + "";
                txtNamSinh.Text = objectKM.NamSinh + "";
                txtPhongBan.Text = objectKM.PhongBan + "";
                txtNhom.Text = objectKM.Nhom + "";
                txtGhiChu.Text = objectKM.GhiChu + "";
                txtDienThoai.Text = objectKM.DoViCanCanhBao + "";
                txtEmail.Text = objectKM.VuViec + "";
                txtCCCD.Text = objectKM.BietDanh + "";

                double diemso = Convert.ToDouble(objectKM.DiemDoiChieuHienThi);
                double diemsoGH = Convert.ToDouble(objectKM.NguongChonTrackbarDoiChieu);
                lblNguong.Text = diemso.ToString("n2") + " / " + diemsoGH.ToString();

                #region Hiện ảnh các ảnh đã đăng ký của đối tượng lên 
                Int64 idNhanVien = objectKM.IdDoiTuong;
                if (idNhanVien > -1)
                {
                    NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(idNhanVien);
                    if (nhanVien != null)
                    {
                        if (nhanVien.ThongTinKhuonMat.Count > 0)
                        {
                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                JsonAnhKhuonMat json = nhanVien.ThongTinKhuonMat[i];
                                {
                                    PictureBox pic = new PictureBox();
                                    pic.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pic.Height = 80;
                                    pic.Width = 80;

                                    string fileAnh = json.fileAnh + "KM.jpg";
                                    if (!AppState.configs.localReport)
                                    {

                                        fileAnh = ImageService.ConvertPathImageToNetworkLink(fileAnh, ImageService.ipMayCATP);

                                    }
                                    ImageService.LoadAnh(fileAnh, pic);
                                    flowLayoutPanel1.Controls.Add(pic);
                                }
                            }
                        }
                    }
                }
                #endregion

                btnDoiAnhGomNhom.Visible = File.Exists(objectKM.PathAIDacTinhKM);

                if (countLapLai > 0)
                {
                    btnDoiAnhGomNhom.Visible = true;
                }
                else
                {
                    btnDoiAnhGomNhom.Visible = false;
                }

                if (picAnhDoiTuong.Image != null)
                {
                    ImageService.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinKhuonMatGiong_Load", ex);
            }
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh;
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    ImageService.SaveImage((Bitmap)picAnhDoiTuong.Image, copyAdrress);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void btnDoiAnhGomNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmHienAnhGomNhom frm = new frmHienAnhGomNhom();
                frm.MaUID = MaUID;
                frm.EVDateTime = objectKM.EventDateTime;
                frm.IDEventMin = objectKM.IdEvent;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDoiAnhGomNhom_Click", ex);
            }
        }

        private int countDemNguoc = 0;
        public int CountDemNguoc
        {
            get { return countDemNguoc; }
            set
            {
                countDemNguoc = value;
                timer1.Start();
                lblTime.Visible = true;
                lblTime.Text = countDemNguoc.ToString();
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (countDemNguoc > 0)
            {
                lblTime.Text = countDemNguoc.ToString();
                countDemNguoc--;
            }
            else
            {
                this.Close();
            }
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh;
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    ImageService.SaveImage(bmpAnhGoc, copyAdrress);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private async void btnTrace_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.EventReportView)) return;
            long eventId = objectKM.IdEvent; // cửa sổ cảnh báo có thể đổi sang sự kiện khác trong lúc đang tìm
            DateTime eventTime = objectKM.EventDateTime;
            await frmTraceRange.OpenTrace(this, btnTrace, eventTime, false, (from, to) => TraceService.FindPerson(eventId, eventTime, from, to));
        }

        private void btnVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            try
            {
                DataTable dt = AppState.configs.Repo.RecordingFiles.GetLatestBefore(Convert.ToInt32(objectKM.MaSoDiemGS), Convert.ToDateTime(objectKM.EventDateTime));
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();
                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (objectKM.EventDateTime - CreationTime).TotalSeconds;
                    VideoPlayback.MoVideoTuView100(deltatime, fileGhiHinh);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser != null)
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string bangEvent = EventTables.Face;
                        Int64 idFaceEvent = objectKM.IdEvent;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        if (frm.LyDo == lido)
                        {
                            var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name } };
                            if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                            {

                            }
                        }
                        else
                        {
                            var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 1 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name }, { "GhiChuKiemDuyet", frm.LyDo } };
                            if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                            {
                            }
                        }

                        AppState.configs.thongTinObjectKhongHienThi.idEvent = objectKM.IdEvent;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 1;
                        AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhuonMatCanhBao";
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
                    frm.ShowDialog();
                }

                this.Close();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXacNhanXuLy_Click", ex);
            }
        }
    }

}
