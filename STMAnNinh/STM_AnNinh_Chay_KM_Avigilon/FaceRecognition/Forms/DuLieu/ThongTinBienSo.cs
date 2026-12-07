

using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.QuanLyXe;
using STM_AnNinh.Models.DoiTuong;
using STM_AnNinh.Models.KetQua;

namespace STM_AnNinh.Forms.DuLieu
{
    public partial class ThongTinBienSo : Form
    {
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        private KetQuaObjectAI objectBS = null;
        public KetQuaObjectAI ObjectBS
        {
            get { return objectBS; }
            set
            {
                objectBS = value;
                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                lblThongTin.Text = objectBS.BienSo + " - " + objectBS.TenCam + " - " + objectBS.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");
                lblBienSo.Text = objectBS.BienSo;

                panelBienSoDen.Visible = (objectBS.IsDoiChieuOK);
                txtBienSoDangKy.Text = objectBS.BienSo;
                txtDonViTruyTim.Text = objectBS.DonViTruyTim;
                txtGhiChu.Text = objectBS.GhiChuBienSoDen;

                if (objectBS.IsDoiChieuOK)
                {
                    lblTieuDe.Text = "THÔNG TIN CẢNH BÁO BIỂN SỐ TRONG DANH SÁCH";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnXacNhanXuLy.BackColor = btnCopyAnh.BackColor = lblTime.BackColor = Color.FromArgb(255, 128, 0);
                    btnAdd.Visible = false;
                }

                if (!objectBS.IsDungDinhDangBS)
                {
                    btnAdd.Visible = false;
                }

                if (File.Exists(objectBS.PathImageAIObj))
                {
                    DungChung.configs.LoadAnh(objectBS.PathImageAIObj, picBienSo);
                }
                else
                {
                    picBienSo.Image = null;
                }

                if (File.Exists(objectBS.PathImageToanCanhVeHinh))
                {
                    picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectBS.PathImageToanCanhVeHinh);
                }
                else
                {
                    picAnhToanCanh.Image = null;
                }
            }
        }

        private int checkStatus = 0; //0 la blacklist, 1 là speciallist

        public ThongTinBienSo()
        {
            InitializeComponent();
        }

        private void ThongTinBienSo_Load(object sender, EventArgs e)
        {
            try
            {
                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                lblThongTin.Text = objectBS.BienSo + " - " + objectBS.TenCam + " - " + objectBS.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");
                lblBienSo.Text = objectBS.BienSo;

                panelBienSoDen.Visible = (objectBS.IsDoiChieuOK);
                txtBienSoDangKy.Text = objectBS.BienSo;
                txtDonViTruyTim.Text = objectBS.DonViTruyTim;
                txtGhiChu.Text = objectBS.GhiChuBienSoDen;

                if (objectBS.IsDoiChieuOK)
                {
                    lblTieuDe.Text = "THÔNG TIN CẢNH BÁO BIỂN SỐ TRONG DANH SÁCH";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = lblTime.BackColor = Color.FromArgb(255, 128, 0);
                    btnAdd.Visible = false;
                }

                if (!objectBS.IsDungDinhDangBS)
                {
                    btnAdd.Visible = false;
                }

                if (File.Exists(objectBS.PathImageAIObj))
                {
                    DungChung.configs.LoadAnh(objectBS.PathImageAIObj, picBienSo);
                }
                else
                {
                    picBienSo.Image = null;
                }

                if (File.Exists(objectBS.PathImageToanCanhVeHinh))
                {
                    picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectBS.PathImageToanCanhVeHinh);
                }
                else
                {
                    picAnhToanCanh.Image = null;
                }

                if (picAnhToanCanh.Image != null)
                {
                    btnBatZoom.Visible = true;
                    DungChung.configs.SaveImage((Bitmap)picAnhToanCanh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }

                txtTenDiemGS.Text = "Tên điểm GS: " + objectBS.TenCam;
                txtKinhDo.Text = "Kinh độ : " + objectBS.KinhDo;
                txtViDo.Text = "Vĩ độ : " + objectBS.ViDo;
            }
            catch (Exception ex)
            {
            }
        }
        private Bitmap VeHinhChuNhatLenAnh (string  pathFile)
        {
            Bitmap image =  new Bitmap(Image.FromFile(pathFile));

            Pen penRed = new Pen(Color.Red, 4);

            using (Graphics g = Graphics.FromImage(image))
            {
                // Create font and brush.
                Font drawFont = new Font("Arial", 40);
                SolidBrush drawBrush = new SolidBrush(Color.Red);
                g.DrawRectangle(penRed, objectBS.RecPhuongTien);
            }
            return image;
        }

        private void picAnhDoiTuong_DoubleClick(object sender, EventArgs e)
        {
            if (picAnhToanCanh.Image != null)
            {
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = picAnhToanCanh.Image;
                frm.ShowDialog();
            }
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (System.IO.File.Exists(objectBS.PathImageToanCanh))
                {
                    saveFileDialog1.FileName = objectBS.PathImageToanCanh.Substring(objectBS.PathImageToanCanh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(objectBS.PathImageToanCanh, copyAdrress);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        #region Dem nguoc Popup
        private int countDemNguoc = 0;
        public int CountDemNguoc
        {
            get { return countDemNguoc; }
            set
            {
                countDemNguoc = value;
                timerAutoClose.Start();
                lblTime.Visible = true;
                lblTime.Text = countDemNguoc.ToString();
            }
        }

        private void timerAutoClose_Tick(object sender, EventArgs e)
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
        #endregion

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (panelXemAnh.Visible == false)
            {
                panelXemAnh.Visible = true;
                StaticPool.MoXemAnh(chromiumWebBrowser1, picAnhToanCanh.Image);
                btnBatZoom.Text = "Tắt Zoom";
                return;
            }
            else
            {
                panelXemAnh.Visible = false;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = "Bật Zoom";
                return;
            }
        }

        private void btnDacTinh_Click(object sender, EventArgs e)
        {
            panelDacTinh.Visible = !panelDacTinh.Visible;
            if (panelDacTinh.Visible)
            {
                panelBienSoDen.Top = panelDacTinh.Top + panelDacTinh.Height + 2;

                panelBienSoDen.Height = (panelXemAnh.Top + panelXemAnh.Height) - panelBienSoDen.Top - 2;
            }
            else
            {
                panelBienSoDen.Top = panelDacTinh.Top;

                panelBienSoDen.Height = (panelXemAnh.Top + panelXemAnh.Height) - panelDacTinh.Top - 2;
            }

            #region  Màubiển
            int mauBien = objectBS.MauBien;
            string tenMaubien = "Biển trắng";
            if (mauBien == 0)
            {
                tenMaubien = "Biển trắng";
                lblMauBien.BackColor = Color.White;
            }
            else if (mauBien == 1)
            {
                tenMaubien = "Biển xanh";
                lblMauBien.BackColor = Color.Blue;
                lblMauBien.ForeColor = Color.White;
            }
            else if (mauBien == 2)
            {
                tenMaubien = "Biển đỏ";
                lblMauBien.BackColor = Color.Green;
                lblMauBien.ForeColor = Color.White;
            }
            else if (mauBien == 3)
            {
                tenMaubien = "Biển vàng";
                lblMauBien.BackColor = Color.Yellow;
            }
            lblMauBien.Text = "Màu biển: " + tenMaubien;
            #endregion

            #region loaixe
            string loaiXe = objectBS.LoaiXeByAI;
            string tenloaixe = "Xe mô tô";
            if (loaiXe == "motor")
                tenloaixe = "Xe mô tô";
            else if (loaiXe == "car")
                tenloaixe = "Ôtô con";
            else if (loaiXe == "truck")
                tenloaixe = "Ôtô tải";
            else if (loaiXe == "bus")
                tenloaixe = "Khách/buýt";
            lblLoaiXe.Text = "Loại xe: " + tenloaixe;
            #endregion

            #region mauxe
            string mauXe = objectBS.MauXe;
            if (tenloaixe.Contains("Ôtô"))
            {
                lblMauXe.ForeColor = Color.Black;
                string tenmauxe = "";
                if (mauXe == "black")//Đen
                {
                    tenmauxe = "Đen";
                    lblMauXe.BackColor = Color.Black;
                    lblMauXe.ForeColor = Color.White;
                }
                else if (mauXe == "white")//trang
                {
                    tenmauxe = "trắng";
                    lblMauXe.BackColor = Color.White;
                }
                else if (mauXe == "gray")//xam
                {
                    tenmauxe = "xám";
                    lblMauXe.BackColor = Color.Gray;
                }
                else if (mauXe == "grey_silver")//xam
                {
                    tenmauxe = "xám bạc";
                    lblMauXe.BackColor = Color.Gray;
                }
                else if (mauXe.Contains("blue"))//Xanh nước biển
                {
                    tenmauxe = "xanh nước biển";
                    lblMauXe.BackColor = Color.Blue;
                }
                else if (mauXe.Contains("red"))//do
                {
                    tenmauxe = "đỏ";
                    lblMauXe.BackColor = Color.Red;
                }
                else if (mauXe.Contains("green"))//Xanh lá cây
                {
                    tenmauxe = "xanh lá cây";
                    lblMauXe.BackColor = Color.Green;
                }
                else if (mauXe.Contains("cyan"))//Xanh lam
                {
                    tenmauxe = "xanh lam";
                    lblMauXe.BackColor = Color.Cyan;
                }
                else if (mauXe.Contains("brown"))//Nau
                {
                    tenmauxe = "nâu";
                    lblMauXe.BackColor = Color.Brown;
                }
                else if (mauXe.Contains("beige"))//Be
                {
                    tenmauxe = "be";
                    lblMauXe.BackColor = Color.Beige;
                }
                else if (mauXe.Contains("bordeaux"))//Đỏ booc-đô
                {
                    tenmauxe = "đỏ bordeaux";
                    lblMauXe.BackColor = Color.Maroon;
                }
                else if (mauXe.Contains("yellow"))//vang
                {
                    tenmauxe = "vàng";
                    lblMauXe.BackColor = Color.Yellow;
                }
                else if (mauXe.Contains("orange"))//cam
                {
                    tenmauxe = "cam";
                    lblMauXe.BackColor = Color.Orange;
                }
                else if (mauXe.Contains("purple") || mauXe.Contains("violet"))//tim
                {
                    tenmauxe = "tím";
                    lblMauXe.BackColor = Color.Purple;
                }
                else if (mauXe.Contains("pink"))//hong
                {
                    tenmauxe = "hồng";
                    lblMauXe.BackColor = Color.Pink;
                }

                lblMauXe.Visible = true;
                lblMauXe.Text = "Màu xe: " + tenmauxe;
            }
            else
                lblMauXe.Visible = false;
            #endregion
        }

        private void picBienSo_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(objectBS.PathImageToanCanh))
            {
                /// Hiển thị và copy ảnh gốc
                Image img = Bitmap.FromFile(objectBS.PathImageToanCanh);
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = img;
                frm.ShowDialog();
            }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (DungChung.configs.currentUser == null)
                {
                    frmMessage frmMsg = new frmMessage();
                    frmMsg.Message = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
                    frmMsg.ShowDialog();
                    return;
                }

                frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Sự kiện biển số lưu ở Elasticsearch (không có cột review như khuôn mặt) nên ghi nhận vào log
                    Configuration.logger.Information("Xac nhan xu ly bien so " + (objectBS != null ? objectBS.BienSo : "") +
                        ", nguoi xu ly: " + DungChung.configs.currentUser.Name + ", ly do: " + frm.LyDo);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            return;
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (DungChung.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (DungChung.configs.currentUser.Has("employee.create"))
                    {
                        btnDacTinh_Click(sender, e);
                        frmChiTietXeCB frm = new frmChiTietXeCB();
                        frm.PlateNumber = lblBienSo.Text;
                        frm.VehicleType = LayGiaTriSauDauHaiCham(lblLoaiXe.Text);
                        frm.VehicleColor = LayGiaTriSauDauHaiCham(lblMauXe.Text);
                        if (checkStatus == 0)
                            frm.IsXeBienSoDen = true;
                        else frm.IsXeBienSoDen = false;
                        Loop:
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            Vehicle vehicleBlackList = DungChung.configs.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);

                            if (vehicleBlackList != null)
                            {
                                if (vehicleBlackList.Status == 0)
                                {
                                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác." : "This license plate already exists on the black vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (vehicleBlackList.Status == 1)
                                {
                                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác." : "This license plate already exists in the special vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                goto Loop;
                            }

                            if (DungChung.configs.AddVehicle(frm.PlateNumber,
                                                            frm.VehicleType,
                                                            frm.VehicleColor,
                                                            frm.VehicleBrand,
                                                            frm.VehicleModel,
                                                            frm.VehicleGroup,
                                                            frm.VehicleDetailInfo,

                                                            frm.OwnerCode,
                                                            frm.OwnerName,
                                                            frm.OwnerBirthday,
                                                            frm.OwnerSex,
                                                            frm.OwnerPhone,
                                                            frm.OwnerAddress,
                                                            frm.OwnerGroup,
                                                            frm.OwnerCompany,
                                                            frm.OwnerDepartment,
                                                            frm.OwnerDetailInfo,

                                                            frm.Nhom,
                                                            frm.DatePhatLenhTim,
                                                            frm.DonViTruyTim,
                                                            frm.LyDoTruyTim,
                                                            frm.DonViCanCanhBao,

                                                            frm.BlackList,
                                                            frm.BlackListGroupName,
                                                            frm.WhiteList,
                                                            frm.WhiteListGroupName,

                                                            frm.Status,
                                                            frm.Description))
                            {
                                DungChung.configs.LoadVehicle();
                                if (checkStatus == 0)
                                {
                                    Configuration.logger.Information("Them bien so den: " + frm.PlateNumber);
                                }
                                else Configuration.logger.Information("Them bien so dac biet: " + frm.PlateNumber);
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
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show("Không thêm được đối tượng: " + ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Lấy phần sau dấu ':' của nhãn dạng "Loại xe: Ôtô con". Không có ':' thì trả về chuỗi rỗng
        // (trước đây Split(':')[1] ném IndexOutOfRange và bị nuốt lỗi nên bấm nút không thấy gì).
        private static string LayGiaTriSauDauHaiCham(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            int i = text.IndexOf(':');
            return i < 0 ? "" : text.Substring(i + 1).Trim();
        }
    }
}
