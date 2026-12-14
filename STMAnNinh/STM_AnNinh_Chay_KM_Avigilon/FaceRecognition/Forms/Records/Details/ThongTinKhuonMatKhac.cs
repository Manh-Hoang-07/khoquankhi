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
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class ThongTinKhuonMatKhac : Form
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

        Bitmap bmpGoc = null;

        public ThongTinKhuonMatKhac()
        {
            InitializeComponent();
        }

        private void ThongTinKhuonMatKhac_Load(object sender, EventArgs e)
        {
            try
            {
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                lblNgayGio.Text = objectKM.TenCam + " " + objectKM.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                AppState.configs.LoadAnh(objectKM.PathImageAIObj, picMatDoiTuong0);
                AppState.configs.LoadAnh(objectKM.PathImageToanCanh, picAnhDoiTuong);
                #region Ve Hinh KM len Anh
                bmpGoc = new Bitmap(picAnhDoiTuong.Image);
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
                        DataTable dt2 = AppState.configs.Try(() => AppState.configs.Repo.Events.GetFacesInSameFrame(objectKM.IdEvent, AppState.configs.isTuoiGioiTinh, listRecString), (DataTable)null);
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
                                    g.DrawString(hoTen, font, Brushes.Green, recx, recy - fontSize);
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

                btnDoiAnhGomNhom.Visible = File.Exists(objectKM.PathAIDacTinhKM);

                if (countLapLai > 0)
                {
                    btnDoiAnhGomNhom.Visible = true;
                }
                else
                {
                    btnDoiAnhGomNhom.Visible = false;
                }

                #region thông tin thêm về tuoi, gioi tinh
                string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                string gioitinhsql = objectKM.GioiTinh;
                if (gioitinhsql == "gioitinh")
                    gioiTinh = "...";
                else if (gioitinhsql == "F")
                    gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";

                int tuoiInt = objectKM.Tuoi;
                string tuoiStr = "...";
                if (tuoiInt == 0)
                    tuoiStr = "...";
                else if (tuoiInt <= 2)
                    tuoiStr = "0-2";
                else if (tuoiInt <= 9)
                    tuoiStr = "3-9";
                else if (tuoiInt <= 19)
                    tuoiStr = "10-19";
                else if (tuoiInt <= 29)
                    tuoiStr = "20-29";
                else if (tuoiInt <= 39)
                    tuoiStr = "30-39";
                else if (tuoiInt <= 49)
                    tuoiStr = "40-49";
                else if (tuoiInt <= 59)
                    tuoiStr = "50-59";
                else if (tuoiInt <= 69)
                    tuoiStr = "60-69";
                else
                    tuoiStr = "70-";

                string camXuc = objectKM.CamXuc + "";
                if (camXuc == "buon")
                    camXuc = StaticPool.language != "en-US" ? "buồn" : "sad";
                else if (camXuc == "tuc_gian")
                    camXuc = StaticPool.language != "en-US" ? "tức giận" : "angry";
                else if (camXuc == "ngac_nhien")
                    camXuc = StaticPool.language != "en-US" ? "ngạc nhiên" : "surprised";
                else
                    camXuc = StaticPool.language != "en-US" ? "không" : "";

                var khauTrang = objectKM.KhauTrang + "";
                var deoKinh = objectKM.DeoKinh + "";
                var rauRia = objectKM.RauRia + "";
                if (khauTrang == "khau_trang")
                    khauTrang = StaticPool.language != "en-US" ? "có" : "wear mask";
                else
                    khauTrang = StaticPool.language != "en-US" ? "không" : "";

                if (deoKinh == "kinh")
                    deoKinh = StaticPool.language != "en-US" ? "kính trắng" : "white glass";
                else if (deoKinh == "kinh_ram")
                    deoKinh = StaticPool.language != "en-US" ? "kính râm" : "sunglass";
                else
                    deoKinh = StaticPool.language != "en-US" ? "không" : "";

                if (rauRia == "rau")
                    rauRia = StaticPool.language != "en-US" ? "có" : "have beard";
                else
                    rauRia = StaticPool.language != "en-US" ? "không" : "";

                lblGioiTinh.Text = StaticPool.language != "en-US" ? "Giới tính: " : "Gender: " + gioiTinh;
                lblTuoi.Text = StaticPool.language != "en-US" ? "Tuổi: " : "Age: " + tuoiStr;
                lblBieuCam.Text = StaticPool.language != "en-US" ? "Biểu cảm: " : "Emotion: " + camXuc;
                lblKhauTrang.Text = StaticPool.language != "en-US" ? "Khẩu trang: " : "Mask: " + khauTrang;
                lblRauRia.Text = StaticPool.language != "en-US" ? "Râu ria: " : "Beard: " + rauRia;
                lblDeoKinh.Text = StaticPool.language != "en-US" ? "Đeo kính: " : "Glass: " + deoKinh;

                #endregion

                txtTenDiemGS.Text = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: " + objectKM.TenCam;
                txtKinhDo.Text = StaticPool.language != "en-US" ? "Kinh độ: " : "Longitude: " + objectKM.KinhDo;
                txtViDo.Text = StaticPool.language != "en-US" ? "Vĩ độ : " : "Latitude: " + objectKM.ViDo;

                if (picAnhDoiTuong.Image != null)
                {
                    btnBatZoom.Visible = true;
                    AppState.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }

                AppState.configs.isKichHienThongTinBS = false;
            }
            catch (Exception ex)
            {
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

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string copyAdrress = saveFileDialog1.FileName;
                    AppState.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, copyAdrress);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (AppState.configs.currentUser.Has("employee.create"))
                    {
                        string tienTo = "NV_";
                        DateTime now = AppState.configs.GetDateTimeFromServer();
                        string pathFileAnh = "";
                        pathFileAnh = AppState.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                        if (File.Exists(objectKM.PathAIDacTinhKM))
                        {
                            File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                            File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                            File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);

                            frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                            frm.hienAnhDangKyNhanh(pathFileAnh);

                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                if (AppState.configs.AddNhanVien(frm.ThongTinNhanVien))
                                {
                                    AppState.configs.LoadNhanviens();
                                    if (AppState.configs.nhanViens.Count >= 10000)
                                    {
                                        frmQuestion frmNew = new frmQuestion();
                                        frmNew.Message = StaticPool.language != "en-US" ? "Do you want to synchronize face data??" : "";
                                        if (frmNew.ShowDialog() == DialogResult.OK)
                                        {
                                            AppState.configs.UpdateCapNhapThongTin();
                                            //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                                        }
                                    }
                                    else
                                        AppState.configs.UpdateCapNhapThongTin();
                                }
                            }
                        }
                        else
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "The face image is not of good enough quality for sample registration";
                            frm.ShowDialog();
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnAdd_Click", ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (AppState.configs.currentUser.Has("employee.update"))
                    {
                        string tienTo = "NV_";
                        DateTime now = AppState.configs.GetDateTimeFromServer();
                        string pathFileAnh = "";
                        pathFileAnh = AppState.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                        if (File.Exists(objectKM.PathAIDacTinhKM))
                        {
                            File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                            File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                            File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);

                            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();

                            frm.fileAnhBoSungNhanh = pathFileAnh;
                            frm.ShowDialog();
                        }
                        else
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "The face image is not of good enough quality for sample registration";
                            frm.ShowDialog();
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnEdit_Click", ex);
            }
        }

        private void btnDoiAnhGomNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmHienAnhGomNhom frm = new frmHienAnhGomNhom();
                frm.MaUID = this.MaUID;
                frm.EVDateTime = objectKM.EventDateTime;
                frm.IDEventMin = objectKM.IdEvent;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDoiAnhGomNhom_Click", ex);
            }
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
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

        private void btnDacTinh_Click(object sender, EventArgs e)
        {
            panelDacTinh.Visible = !panelDacTinh.Visible;
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string copyAdrress = saveFileDialog1.FileName;
                    AppState.configs.SaveImage(bmpGoc, copyAdrress);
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
                if (AppState.configs.currentUser != null)
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string bangEvent = "tbl_face_events";
                        Int64 idFaceEvent = objectKM.IdEvent;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        string reviewer = AppState.configs.currentUser.Name;
                        bool isSkip = frm.LyDo == lido;
                        string reviewNote = frm.LyDo;
                        Int64 reviewId = idFaceEvent;
                        string reviewTable = bangEvent;
                        AppState.configs.Try(() => { AppState.configs.Repo.Events.SetReview(reviewTable, reviewId, isSkip ? 2 : 1, reviewer, isSkip ? null : reviewNote); return true; });

                        AppState.configs.thongTinObjectKhongHienThi.idEvent = objectKM.IdEvent;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 1;
                        AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhuonMat";
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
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
