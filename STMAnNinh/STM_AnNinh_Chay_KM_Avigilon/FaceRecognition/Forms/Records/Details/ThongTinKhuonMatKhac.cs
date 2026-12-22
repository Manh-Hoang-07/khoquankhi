using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Models.Results;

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
            ApplyLanguage();
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Face information";
            lblTieuDe.Text = "Face";
            btnXacNhanXuLy.Text = "Confirm";
            btnCopyAnh.Text = "Save image";
            btnCopyAnhGoc.Text = "Save original";
            btnDoiAnhGomNhom.Text = "Show grouped images";
            btnAdd.Text = "Register face";
            btnEdit.Text = "Add to an existing person";
            lblCap_picMatDoiTuong0.Text = "Detected";
            lblKey_lblNgayGio.Text = "Time";
        }

        private void ThongTinKhuonMatKhac_Load(object sender, EventArgs e)
        {
            try
            {
                lblCamera.Text = string.IsNullOrWhiteSpace(objectKM.TenCam) ? "—" : objectKM.TenCam;
                lblNgayGio.Text = objectKM.EventDateTime.ToString("dd/MM/yyyy  HH:mm:ss");
                btnDoiAnhGomNhom.Visible = countLapLai > 0;
                if (mapCard.ShowLocation(objectKM.ViDo, objectKM.KinhDo)) GrowForMap();

                ImageService.LoadAnh(objectKM.PathImageAIObj, picMatDoiTuong0);
                HienAnhToanCanh();

                AppState.configs.isKichHienThongTinBS = false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinKhuonMatKhac_Load", ex);
            }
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

        /// <summary>Ảnh toàn cảnh, khoanh các khuôn mặt trong khung hình (mặt đang xem màu đỏ).</summary>
        void HienAnhToanCanh()
        {
            Image image = ReportImages.Load(objectKM.PathImageToanCanh);
            if (image == null) return;
            bmpGoc = new Bitmap(image);

            const int fontSize = 30;
            using (Graphics g = Graphics.FromImage(image))
            using (Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Pen pen = new Pen(Color.Yellow, 2))
            using (Pen penCurrent = new Pen(Color.Red, 5))
            {
                string listRecString = objectKM.ListFaceRecs;
                List<Rectangle> listRecs = JsonConvert.DeserializeObject<List<Rectangle>>(listRecString ?? "");
                if (listRecs != null && listRecs.Count > 0)
                {
                    g.DrawRectangles(pen, listRecs.ToArray());
                    if (listRecs.Count > 1)
                        VeTenCacKhuonMatKhac(g, font, listRecString, fontSize);
                }

                g.DrawRectangle(penCurrent, new Rectangle(objectKM.FaceRecX, objectKM.FaceRecY, objectKM.FaceRecWidth, objectKM.FaceRecHeight));
                if (!string.IsNullOrEmpty(objectKM.TenDoiTuong))
                    g.DrawString(objectKM.TenDoiTuong, font, Brushes.Red, objectKM.FaceRecX, objectKM.FaceRecY - fontSize);
            }
            picAnhDoiTuong.Image = image;
        }

        void VeTenCacKhuonMatKhac(Graphics g, Font font, string listRecString, int fontSize)
        {
            DataTable table = AppState.Database.Try(() => AppState.configs.Repo.Events.GetFacesInSameFrame(objectKM.IdEvent, AppState.configs.isTuoiGioiTinh, listRecString), (DataTable)null);
            if (table == null) return;
            foreach (DataRow row in table.Rows)
            {
                string hoTen = row["employee_name"].ToString();
                if (hoTen != "")
                    g.DrawString(hoTen, font, Brushes.Green, Convert.ToInt32(row["face_rec_x"].ToString()), Convert.ToInt32(row["face_rec_y"].ToString()) - fontSize);
            }
        }

        /// <summary>Lưu ảnh toàn cảnh: image là bản có khoanh khuôn mặt hoặc ảnh gốc.</summary>
        void LuuAnh(Image image)
        {
            if (image == null) return;
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    ImageService.SaveImage((Bitmap)image, saveFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được ảnh khuôn mặt", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            LuuAnh(picAnhDoiTuong.Image);
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            LuuAnh(bmpGoc);
        }

        /// <summary>Bấm đúp tiêu đề để hiện nút thêm ảnh vào đối tượng đã có.</summary>
        private void lblTieuDe_DoubleClick(object sender, EventArgs e)
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (AccessManager.currentUser.Has("employee.create"))
                    {
                        string tienTo = "NV_";
                        DateTime now = DateTime.Now;
                        string pathFileAnh = "";
                        pathFileAnh = ImageService.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                        if (File.Exists(objectKM.PathAIDacTinhKM))
                        {
                            File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                            File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                            File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);

                            frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                            frm.hienAnhDangKyNhanh(pathFileAnh);

                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                if (EmployeeService.AddNhanVien(frm.ThongTinNhanVien))
                                {
                                    EmployeeService.LoadNhanviens();
                                    if (EmployeeService.nhanViens.Count >= 10000)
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
                if (AccessManager.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (AccessManager.currentUser.Has("employee.update"))
                    {
                        string tienTo = "NV_";
                        DateTime now = DateTime.Now;
                        string pathFileAnh = "";
                        pathFileAnh = ImageService.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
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

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser != null)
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
