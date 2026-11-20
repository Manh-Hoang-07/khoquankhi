
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using GMap.NET;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.MapProviders;
using SilverSea.Video.Tools;
using System.Net;

using System.Runtime.InteropServices;
using System.Linq;
using FontAwesome.Sharp;
using System.Data;

namespace STM_KhaiThac_AnNinh
{
    public partial class ThongTinBienSo : Form
    {

        //public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        private KetQuaObjectAI objectBS = null;
        public KetQuaObjectAI ObjectBS
        {
            get { return objectBS; }
            set
            {
                objectBS = value;
            }
        }

        public ThongTinBienSo()
        {
            InitializeComponent();




            lblTieuDe.BackColor = 
            lblThongTin.BackColor = 
            btnCopyAnh.BackColor =
            lblTime.BackColor = 
            btnXacNhanXuLy.BackColor = 
            StaticPool.SilverSeaColors.Color_PanelTop;
            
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

                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = lblTime.BackColor = btnXacNhanXuLy.BackColor = Color.FromArgb(255, 128, 0);

                    btnAdd.Visible = false;
                }

                MainForm.configs.LoadAnh(objectBS.PathImageAIObj, picBienSo);
                //MainForm.configs.LoadAnh(objectBS.PathImageToanCanhVeHinh, picAnhToanCanh);

                WebClient client = new WebClient();
                Stream stream = client.OpenRead(objectBS.PathImageToanCanhVeHinh);
                Bitmap image = new Bitmap(stream);
                Pen penRed = new Pen(Color.Red, 4);
                using (Graphics g = Graphics.FromImage(image))
                {
                    // Create font and brush.
                    Font drawFont = new Font("Arial", 40);
                    SolidBrush drawBrush = new SolidBrush(Color.Red);
                    g.DrawRectangle(penRed, objectBS.RecPhuongTien);
                }
                picAnhToanCanh.Image = image;
                stream.Flush();
                stream.Close();
                client.Dispose();


                //if (File.Exists(objectBS.PathImageAIObj))
                //{
                //    picBienSo.Image = new Bitmap(Image.FromFile(objectBS.PathImageAIObj));
                //}
                //else
                //{
                //    picBienSo.Image = null;
                //}

                //if (File.Exists(objectBS.PathImageToanCanhVeHinh))
                //{
                //    picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectBS.PathImageToanCanhVeHinh);
                //}
                //else
                //{
                //    picAnhToanCanh.Image = null;
                //}

                if (picAnhToanCanh.Image != null)
                {
                    btnBatZoom.Visible = true;
                    MainForm.configs.SaveImage((Bitmap)picAnhToanCanh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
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
                }
                else if (mauBien == 2)
                {
                    tenMaubien = "Biển đỏ";
                    lblMauBien.BackColor = Color.Green;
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
                //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
                //if (loaiXe == "")
                //    tenloaixe = "Xe máy điện";
                //else if (loaiXe == "")
                //    tenloaixe = "Xe gắn máy";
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
                    else if (mauXe.Contains("blue"))//Xanh nước biển
                    {
                        tenmauxe = "xanh nước biển";
                        lblMauXe.BackColor = Color.Blue;
                    }
                    else if (mauXe.Contains("red"))//do
                    {
                        tenmauxe = "đỏ";
                        lblMauXe.BackColor = Color.Green;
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

                txtTenDiemGS.Text = "Tên điểm GS: " + objectBS.TenCam;
                txtKinhDo.Text = "Kinh độ : " + objectBS.KinhDo;
                txtViDo.Text = "Vĩ độ : " + objectBS.ViDo;

                khoiTaoMapControl();

                hienViTriCamera();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }


        }
        private Bitmap VeHinhChuNhatLenAnh(string pathFile)
        {

            Bitmap image = new Bitmap(Image.FromFile(pathFile));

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
                string fileAnhToanCanhVeHinh = objectBS.PathImageToanCanhVeHinh;
                if (picAnhToanCanh.Image != null && fileAnhToanCanhVeHinh != "")
                {
                    saveFileDialog1.FileName = fileAnhToanCanhVeHinh.Substring(fileAnhToanCanhVeHinh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = new Bitmap(picAnhToanCanh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            MainForm.configs.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #region Map
        GMapOverlay markers = new GMapOverlay("markers");

        private void khoiTaoMapControl()
        {
            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = 100;//Maximum Zoom
            map.Zoom = 12;


            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.DragButton = MouseButtons.Left;
            map.MapProvider = GMapProviders.GoogleMap;
            map.ShowCenter = false;

            map.SetPositionByKeywords("Hanoi, Vietnam");

        }

        private void hienViTriCamera()
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();

                double _vido = Convert.ToDouble(objectBS.ViDo);
                double _kinhDo = Convert.ToDouble(objectBS.KinhDo);

                PointLatLng pointCam = new PointLatLng(_vido, _kinhDo);
                Bitmap iconCam = Properties.Resources.blue;

                GMarkerGoogle marker = new GMarkerGoogle(pointCam, iconCam);
                marker.ToolTip = new GMapToolTip(marker);
                marker.ToolTip.Fill = new SolidBrush(Color.DarkOrange);
                marker.ToolTip.Foreground = new SolidBrush(Color.White);
                marker.ToolTip.Stroke = new Pen(new SolidBrush(Color.Red));
                marker.ToolTip.Offset = new Point(30, -30);

                marker.ToolTipMode = MarkerTooltipMode.Always;
                marker.ToolTipText = $"BIỂN SỐ XE: {objectBS.BienSo}.\n - Tên điểm GS: {objectBS.TenCam}.\n - Vĩ độ: {pointCam.Lat}.\n - Kinh độ: {pointCam.Lng}";



                markers.Markers.Add(marker);
                map.Overlays.Add(markers);

                map.Position = pointCam;

                map.Zoom--;
                map.Zoom++;

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #endregion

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
            panelXemAnh.Visible = true;
            chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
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
        }

        private void btnVideo_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = MainForm.configs.Repo.RecordingFiles.GetLatestBefore(Convert.ToInt32(objectBS.MaSoDiemGS), Convert.ToDateTime(objectBS.EventDateTime));
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();
                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (objectBS.EventDateTime - CreationTime).TotalSeconds;
                    MainForm.configs.MoVideoTuView100(deltatime, fileGhiHinh);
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
                //if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
                if (MainForm.configs.currentUser != null)
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string idEvent = objectBS.idElasticBienSo;
                        string bangEvent = "tbleventbs_" + objectBS.EventDateTime.ToString("yyyy_MM");

                        //TocDoXe = 2, //tuong ung TrangThaiKiemDuyet
                        //LyDoBoBienSo = frm.LyDo,//tuong ung GhiChuKiemDuyet
                        //ChucVu = MainForm.configs.currentUser.Name //tuong ung NguoiKiemDuyet


                        if (frm.LyDo == "Bỏ qua")
                        {
                            var response = MainForm.configs.clientES.Update<BienSoLuuES, BienSoLuuES_KiemDuyet>(idEvent, d => d
                            .Index(bangEvent)
                            .Doc(new BienSoLuuES_KiemDuyet
                            {
                                TocDoXe = 2,
                                LyDoBoBienSo = frm.LyDo,
                                ChucVu = MainForm.configs.currentUser.Name
                            }));
                            if (response.Result == Nest.Result.Updated)
                            {

                            }
                        }
                        else
                        {
                            var response = MainForm.configs.clientES.Update<BienSoLuuES, BienSoLuuES_KiemDuyet>(idEvent, d => d
                            .Index(bangEvent)
                            .Doc(new BienSoLuuES_KiemDuyet
                            {
                                TocDoXe = 1,
                                LyDoBoBienSo = frm.LyDo,
                                ChucVu = MainForm.configs.currentUser.Name
                            }));
                            if (response.Result == Nest.Result.Updated)
                            {

                            }
                        }


                        MainForm.configs.thongTinObjectKhongHienThi.idElasticBienSo = idEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 2;
                        if (objectBS.IsDoiChieuOK)
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSoCanhBao";
                        else
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";

                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    ///frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
            this.Close();
        }
        private int checkStatus = 0;
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True"))
                    {
                        btnDacTinh_Click(sender, e);
                        frmChiTietXeCB frm = new frmChiTietXeCB();
                        frm.PlateNumber = lblBienSo.Text;
                        // nhãn có dạng "Loại xe: Ôtô con"; nhãn chưa có giá trị (không có dấu ':') thì để trống, không văng lỗi
                        string[] loaiXeParts = lblLoaiXe.Text.Split(':');
                        string[] mauXeParts = lblMauXe.Text.Split(':');
                        frm.VehicleType = loaiXeParts.Length > 1 ? loaiXeParts[1] : "";
                        frm.VehicleColor = mauXeParts.Length > 1 ? mauXeParts[1] : "";
                        if (checkStatus == 0)
                            frm.IsXeBienSoDen = true;
                        else frm.IsXeBienSoDen = false;
                        Loop:
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            Vehicle vehicleBlackList = MainForm.configs.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);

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

                            if (MainForm.configs.AddVehicle(frm.PlateNumber,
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
                                MainForm.configs.LoadVehicle();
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
            }
        }
    }

}
