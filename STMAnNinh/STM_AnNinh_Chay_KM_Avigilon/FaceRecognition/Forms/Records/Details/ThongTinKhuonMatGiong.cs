using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Tracing;
using STM_AnNinh.Forms.Tracing;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class ThongTinKhuonMatGiong : Form
    {
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;
            }
        }

        Bitmap bmpAnhGoc = null;
        private int countDemNguoc = 0;

        public ThongTinKhuonMatGiong()
        {
            InitializeComponent();
            btnTrace.Visible = AccessManager.Can("event_report.view");
        }

        private void ThongTinKhuonMatGiong_Load(object sender, EventArgs e)
        {
            try
            {
                btnDoiAnhGomNhom.Visible = true;
                btnBatZoom.Visible = true;
                lblTieuDe.Text = StaticPool.language != "en-US" ? "KHUÔN MẶT PHÁT HIỆN " : "FACE:  " + $"-{objectKM.TenCam}";
                lblNgayGio.Text = objectKM.TenCam + " " + objectKM.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");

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
                        DataTable dt2 = AppState.Database.Try(() => AppState.configs.Repo.Events.GetFacesInSameFrame(objectKM.IdEvent, AppState.configs.isTuoiGioiTinh, listRecString), (DataTable)null);
                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            for (int i = 0; i < dt2.Rows.Count; i++)
                            {
                                DataRow dtr2 = dt2.Rows[i];
                                string hoTen = dtr2["employee_name"].ToString();
                                if (hoTen != "")
                                {
                                    int recx = Convert.ToInt32(dtr2["face_rec_x"].ToString());
                                    int recy = Convert.ToInt32(dtr2["face_rec_y"].ToString());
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

                using (Graphics g2= Graphics.FromImage(image2))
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
                                    pic.Height = picKhuonMatTemp.Height;
                                    pic.Width = picKhuonMatTemp.Width;
                                    ImageService.LoadAnh(json.fileAnh + "KM.jpg", pic);
                                    flowLayoutPanel1.Controls.Add(pic);
                                }
                            }
                        }
                    }
                }
                #endregion

                string maKhongMoCua = objectKM.MaKhongMoCua;
                if (maKhongMoCua.Contains("999"))
                {
                    lblTieuDe.Text += StaticPool.language != "en-US" ? " - NGHI NGỜ GIẢ MẠO" : " - SPOOFING";
                }

                btnDoiAnhGomNhom.Visible = File.Exists(objectKM.PathAIDacTinhKM);

                if (countLapLai > 0)
                {
                    btnDoiAnhGomNhom.Visible = true;
                }
                else
                {
                    btnDoiAnhGomNhom.Visible = false;
                }
                txtTenDiemGS.Text = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: " + objectKM.TenCam;
                txtKinhDo.Text = StaticPool.language != "en-US" ? "Kinh độ : " : "Longitude: " + objectKM.KinhDo;
                txtViDo.Text = StaticPool.language != "en-US" ? "Vĩ độ : " : "Latitude: " + objectKM.ViDo;

                if (picAnhDoiTuong.Image != null)
                {
                    btnBatZoom.Visible = true;
                    ImageService.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }

                AppState.configs.isKichHienThongTinBS = false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinKhuonMatGiong_Load", ex);
            }
        }

        private void picAnhDoiTuong_DoubleClick(object sender, EventArgs e)
        {
            if (picAnhDoiTuong.Image != null)
            {
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = picAnhDoiTuong.Image;
                frm.ShowDialog();
            }
        }

        private async void btnTrace_Click(object sender, EventArgs e)
        {
            // người dùng đang thao tác: thôi đếm ngược tự đóng
            timer1.Stop();
            lblTime.Visible = false;
            long eventId = objectKM.IdEvent;
            await frmTraceRange.OpenTrace(this, btnTrace, objectKM.EventDateTime, objectKM.TenDoiTuong, (from, to) => TraceService.FindPerson(eventId, from, to));
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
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

        private void picKhuonMatTemp_DoubleClick(object sender, EventArgs e)
        {
        }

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

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (panelXemAnh.Visible == false)
            {
                panelXemAnh.Visible = true;
                StaticPool.MoXemAnh(chromiumWebBrowser1, picAnhDoiTuong.Image);
                btnBatZoom.Text = "Off Zoom";
                return;
            }
            else
            {
                panelXemAnh.Visible = false;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = "Zoom";
                return;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string copyAdrress = saveFileDialog1.FileName;
                    ImageService.SaveImage(bmpAnhGoc, copyAdrress);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if(AccessManager.currentUser != null)
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string bangEvent = "tbl_face_events";
                        Int64 idFaceEvent = objectKM.IdEvent;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        string reviewer = AccessManager.currentUser.Name;
                        bool isSkip = frm.LyDo == lido;
                        string reviewNote = frm.LyDo;
                        Int64 reviewId = idFaceEvent;
                        string reviewTable = bangEvent;
                        AppState.Database.Try(() => { AppState.configs.Repo.Events.SetReview(reviewTable, reviewId, isSkip ? 2 : 1, reviewer, isSkip ? null : reviewNote); return true; });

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
