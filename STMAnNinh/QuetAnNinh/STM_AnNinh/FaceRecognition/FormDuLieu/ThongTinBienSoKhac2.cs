

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
//using GMap.NET.MapProviders;
//using GMap.NET;
//using GMap.NET.WindowsForms.Markers;
//using GMap.NET.WindowsForms;
using SilverSea.Video.Tools;
using System.Runtime.InteropServices;
using Nest;
using System.Net;
using System.Drawing.Imaging;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;
using Result = Nest.Result;

namespace STM_AnNinh
{
    public partial class ThongTinBienSoKhac2 : Form
    {
        public ThongTinBienSoKhac2()
        {
            InitializeComponent();

        }

        public string thongtin = "";


        public string idElasticBienSo = "";
        public string tenBang = "";
        private string idElasticBienSo_LoadDatabase = "";
        public string bienso = "";
        public string vehicleImagePath = "";

        public string loaiBaoCao = "";

        string fileAnhGoc = "";//dung de copy file anh
        bool isCanhBao = false;
        
        private void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {

                lblThongTin.Text = thongtin;

                string idEvent = idElasticBienSo;
                string bangEvent = tenBang;

                Configuration.logger.Information("hien bien so " + vehicleImagePath);
                if (!vehicleImagePath.Contains("DuLieuAnh"))
                {
                    vehicleImagePath = @"E:\DuLieuAnh\" + vehicleImagePath.Substring(25, vehicleImagePath.Length - 4 - 25);
                }
                Configuration.logger.Information("hien bien so 2 " + vehicleImagePath);

                ISearchResponse<BienSoLuuES> response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                       .Index(bangEvent) //or specify index via settings.DefaultIndex("mytweetindex");
                       .Size(1)
                       .Query(q => q
                           .Bool(b => b
                               .Must(mu => mu
                                   .Match(m => m
                                       .Field(f => f.PlateNumber)
                                       .Query(bienso)
                                   ), mu => mu
                                   .Match(m => m
                                       .Field(f => f.PathImageToanCanh)
                                       .Query(vehicleImagePath)
                                   )
                               )

                           )
                       )
                   );

                if (response.IsValid)
                {

                    foreach (IHit<BienSoLuuES> item in response.Hits)
                    {
                        DateTime dtTime = MainForm.configs.ConvertDatetimeFromES(item.Source.EventDateTime);
                        string bienSo = item.Source.PlateNumber;
                        lblBienSo.Text = bienSo;
                        bool isDoiChieuThanhCong = item.Source.IsDoiChieuThanhCong;
                        if (isDoiChieuThanhCong)
                        {
                            txtBienSoDangKy.Text = bienSo;
                            txtDonViTruyTim.Text = item.Source.DonVi;
                            txtGhiChu.Text = item.Source.GhiChuDoiTuong;
                            panelBienSoDen.Visible = true;
                        }

                        idElasticBienSo_LoadDatabase = item.Id;

                        //string imageFile = item.Source.VehicleImagePath;
                        //string fileAnhGoc = imageFile;

                        //if (imageFile.Contains("BBAI"))
                        //{
                        //    int indexBBAI = imageFile.IndexOf("BBAI");
                        //    fileAnhGoc = fileAnhGoc.Substring(0, indexBBAI) + "BBAI.jpg";
                        //}
                        //string ipMayXuLy = Configuration.ipMayXuLyBienSo;
                        //if (dtTime.AddDays(1).Date >= DateTime.Now.Date)
                        //{
                        //    ipMayXuLy = item.Source.IPMay;
                        //}
                        //currentIPMay = ipMayXuLy;
                        //currentFileAnhGoc = fileAnhGoc;
                        //MainForm.configs.LoadAnh(imageFile + ".jpg", picMatDoiTuong0);
                        //MainForm.configs.LoadAnh(fileAnhGoc + ".VeHinh.jpg", picAnhDoiTuong);

                        string pathImageBienSo = item.Source.PathImageBienSo;
                        string pathImagePhuongTien = item.Source.PathImagePhuongTien;
                        string pathImageToanCanh = item.Source.PathImageToanCanh;
                        string pathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;


                        if (MainForm.configs.ipMayTinh != item.Source.IPMay)
                        {
                            pathImageBienSo = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            pathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            pathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            pathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }

                        MainForm.configs.LoadAnh(pathImageBienSo, picMatDoiTuong0);
                        MainForm.configs.LoadAnh(pathImageToanCanhVeHinh, picAnhDoiTuong);

                        #region  Màubiển
                        int mauBien = item.Source.MauBien;
                        string plateColor = StaticPool.language != "en-US" ? "Màu biển: " : "Plate Color: ";

                        string tenMaubien = StaticPool.language != "en-US" ? "Biển trắng" : "White";
                        if (mauBien == 0)
                        {
                            tenMaubien = StaticPool.language != "en-US" ? "Biển trắng" : "White";
                            lblMauBien.BackColor = Color.White;
                        }
                        else if (mauBien == 1)
                        {
                            tenMaubien = StaticPool.language != "en-US" ? "Biển xanh" : "Blue";
                            lblMauBien.BackColor = Color.Blue;
                        }
                        else if (mauBien == 2)
                        {
                            tenMaubien = StaticPool.language != "en-US" ? "Biển đỏ" : "Red";
                            lblMauBien.BackColor = Color.Green;
                        }
                        else if (mauBien == 3)
                        {
                            tenMaubien = StaticPool.language != "en-US" ? "Biển vàng" : "Yellow";
                            lblMauBien.BackColor = Color.Yellow;
                        }
                        lblMauBien.Text = plateColor + tenMaubien;
                        #endregion

                        #region loaixe
                        string loaiXeText = StaticPool.language != "en-US" ? "Loại xe: " : "Vehicle Type: ";
                        string tenloaixe = "Xe mô tô";
                        //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
                        if (item.Source.VehicleType == 0 || item.Source.VehicleType == 1)
                            tenloaixe = StaticPool.language != "en-US" ? "Xe mô tô" : "Motor";
                        else if (item.Source.VehicleType == 2)
                            tenloaixe = StaticPool.language != "en-US" ? "Ôtô con" : "Car";
                        else if (item.Source.VehicleType == 3)
                            tenloaixe = StaticPool.language != "en-US" ? "Ôtô tải" : "Truck";
                        else if (item.Source.VehicleType == 4)
                            tenloaixe = StaticPool.language != "en-US" ? "Ôtô khách" : "Bus";
                        lblLoaiXe.Text = loaiXeText + tenloaixe;
                        #endregion

                        if (tenloaixe.Contains("Ôtô"))
                        {
                            lblMauXe.ForeColor = Color.Black;
                            string mauxe = "";
                            if (item.Source.MauXe == "black")//Đen
                            {
                                mauxe = "Đen";
                                lblMauXe.BackColor = Color.Black;
                                lblMauXe.ForeColor = Color.White;
                            }
                            else if (item.Source.MauXe == "white")//trang
                            {
                                mauxe = "trắng";
                                lblMauXe.BackColor = Color.White;
                            }
                            else if (item.Source.MauXe == "gray" || item.Source.MauXe.Contains("grey"))//xam
                            {
                                mauxe = "xám";
                                lblMauXe.BackColor = Color.Gray;
                            }
                            else if (item.Source.MauXe.Contains("blue"))//Xanh nước biển
                            {
                                mauxe = "xanh nước biển";
                                lblMauXe.BackColor = Color.Blue;
                            }
                            else if (item.Source.MauXe.Contains("red"))//do
                            {
                                mauxe = "đỏ";
                                lblMauXe.BackColor = Color.Red;
                            }
                            else if (item.Source.MauXe.Contains("green"))//Xanh lá cây
                            {
                                mauxe = "xanh lá cây";
                                lblMauXe.BackColor = Color.Green;
                            }
                            else if (item.Source.MauXe.Contains("cyan"))//Xanh lam
                            {
                                mauxe = "xanh lam";
                                lblMauXe.BackColor = Color.Cyan;
                            }
                            else if (item.Source.MauXe.Contains("brown"))//Nau
                            {
                                mauxe = "nâu";
                                lblMauXe.BackColor = Color.Brown;
                            }
                            else if (item.Source.MauXe.Contains("beige"))//Be
                            {
                                mauxe = "be";
                                lblMauXe.BackColor = Color.Beige;
                            }
                            else if (item.Source.MauXe.Contains("bordeaux"))//Đỏ booc-đô
                            {
                                mauxe = "đỏ bordeaux";
                                lblMauXe.BackColor = Color.Maroon;
                            }
                            else if (item.Source.MauXe.Contains("yellow"))//vang
                            {
                                mauxe = "vàng";
                                lblMauXe.BackColor = Color.Yellow;

                            }
                            else if (item.Source.MauXe.Contains("orange"))//cam
                            {
                                mauxe = "cam";
                                lblMauXe.BackColor = Color.Orange;

                            }
                            else if (item.Source.MauXe.Contains("purple") || item.Source.MauXe.Contains("violet"))//tim
                            {
                                mauxe = "tím";
                                lblMauXe.BackColor = Color.Purple;

                            }
                            else if (item.Source.MauXe.Contains("pink"))//hong
                            {
                                mauxe = "hồng";
                                lblMauXe.BackColor = Color.Pink;
                            }

                            lblMauXe.Visible = true;
                            lblMauXe.Text = "Màu xe: " + mauxe;
                        }
                        else if (tenloaixe.Contains("Car") || tenloaixe.Contains("Truck") || tenloaixe.Contains("Bus"))
                        {

                            lblMauXe.Visible = true;
                            lblMauXe.Text = "Vehicle color: " + item.Source.MauXe;
                        }
                        else
                            lblMauXe.Visible = false;

                        isCanhBao = item.Source.IsDoiChieuThanhCong;

                        if (picAnhDoiTuong.Image != null)
                        {
                            System.Drawing.Image image = picAnhDoiTuong.Image;
                            using (Graphics g = Graphics.FromImage(image))
                            {
                                //Font font = new Font("Arial", 20, FontStyle.Bold, GraphicsUnit.Pixel);
                                //Font fontNho = new Font("Arial", 14, FontStyle.Bold, GraphicsUnit.Pixel);
                                SolidBrush blueBrush = new SolidBrush(Color.Red);
                                Pen penRed = new Pen(Color.Red, 5);

                                Rectangle recVePhuongTien = Rectangle.Empty;
                                string recLoaiXe = item.Source.RecPhuongTien;
                                if (recLoaiXe.Length > 6 && recLoaiXe.Contains(";"))
                                {

                                }
                                else
                                {
                                    recLoaiXe = item.Source.RecBienSo;
                                }

                                // Create font and brush.
                                Font drawFont = new Font("Arial", 40);
                                SolidBrush drawBrush = new SolidBrush(Color.Red);

                                if (recLoaiXe.Length > 6 && recLoaiXe.Contains(";"))
                                {
                                    string[] recLoaiXe_split = recLoaiXe.Split(';');
                                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                                    int.TryParse(recLoaiXe_split[0], out rec_x);
                                    int.TryParse(recLoaiXe_split[1], out rec_y);
                                    int.TryParse(recLoaiXe_split[2], out rec_w);
                                    int.TryParse(recLoaiXe_split[3], out rec_h);
                                    recVePhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                                    g.DrawRectangle(penRed, recVePhuongTien);

                                    //g.DrawString("cao/rong " + (double)rec_h / rec_w, drawFont, drawBrush, rec_x, rec_y);
                                }
                            }
                        }

                        ViDo = item.Source.ViDo;
                        KinhDo = item.Source.KinhDo;
                        TenCam = item.Source.ViTri;
                        break;
                    }
                }
                btnXacNhanXuLy.Visible = isCanhBao;

                if (picAnhDoiTuong.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");

                    //khoiTaoMapControl();
                    //hienViTriCamera();
                }

                if (ViDo != 0 && KinhDo != 0)
                {
                    khoiTaoMapControl();

                    hienViTriCamera();
                }
                else
                {
                    // Ẩn Panel2
                    splitContainer1.Panel2Collapsed = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        GMapOverlay markers = new GMapOverlay("markers");
        double ViDo = 0;
        double KinhDo = 0;
        string TenCam = "";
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

                double _vido = 0;
                double _kinhDo = 0;
                double.TryParse(ViDo + "", out _vido);
                double.TryParse(KinhDo + "", out _kinhDo);

                if (_vido != 0 && _kinhDo != 0)
                {
                    txtTenDiemGS.Visible = true;
                    map.Visible = true;
                }
                else
                {
                    // Ẩn Panel2
                    splitContainer1.Panel2Collapsed = true;
                }
                PointLatLng pointCam = new PointLatLng(_vido, _kinhDo);
                Bitmap iconCam = Properties.Resources.blue;

                GMarkerGoogle marker = new GMarkerGoogle(pointCam, iconCam);
                marker.ToolTip = new GMapToolTip(marker);
                marker.ToolTip.Fill = new SolidBrush(Color.DarkOrange);
                marker.ToolTip.Foreground = new SolidBrush(Color.White);
                marker.ToolTip.Stroke = new Pen(new SolidBrush(Color.Red));
                marker.ToolTip.Offset = new Point(30, -30);

                marker.ToolTipMode = MarkerTooltipMode.Always;
                string bsText = StaticPool.language != "en-US" ? "Biển số xe: " : "Plate number: ";
                string locationText = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: ";
                string viDoText = StaticPool.language != "en-US" ? "Vĩ độ" : "Lat";
                string kinhDoText = StaticPool.language != "en-US" ? "Kinh độ" : "Long";
                marker.ToolTipText = $"{bsText} {bienso}.\n - {locationText} {TenCam}.\n - {viDoText}: {pointCam.Lat}.\n - {kinhDoText}: {pointCam.Lng}";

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
                Bitmap bmp = new Bitmap(picAnhDoiTuong.Image);
                saveFileDialog1.FileName = fileAnhGoc.Substring(fileAnhGoc.LastIndexOf("\\") + 1);
                //saveFileDialog1.FileName = "anh" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    //System.IO.File.Copy(fileAnhGoc, copyAdrress);              
                    bmp.Save(copyAdrress, ImageFormat.Jpeg);
                }

            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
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

        private void btnDacTinh_Click(object sender, EventArgs e)
        {
            panelDacTinh.Visible = !panelDacTinh.Visible;
            if (panelDacTinh.Visible)
            {
                panelBienSoDen.Location = new Point(3, 341);
                panelBienSoDen.Height = 375;
            }
            else
            {
                panelBienSoDen.Location = new Point(3, 182);
                panelBienSoDen.Height = 534;
            }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //TocDoXe = 2, //tuong ung TrangThaiKiemDuyet
                        //LyDoBoBienSo = frm.LyDo,//tuong ung GhiChuKiemDuyet
                        //ChucVu = MainForm.configs.currentUser.Name //tuong ung NguoiKiemDuyet

                        string idEvent = idElasticBienSo;
                        string bangEvent = tenBang;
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
                            if (response.Result == Result.Updated)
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
                            if (response.Result == Result.Updated)
                            {

                            }
                        }

                        MainForm.configs.thongTinObjectKhongHienThi.idElasticBienSo = idElasticBienSo;
                        MainForm.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 2;
                        if (isCanhBao)
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSoCanhBao";
                        else
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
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
                Configuration.logger.Error(ex.ToString());
            }
        }

        bool isHienAnhTC = false;
        string currentFileAnhGoc = "";
        string currentIPMay = "";
        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            if (!isHienAnhTC)
            {
                isHienAnhTC = true;
                MainForm.configs.LoadAnh(currentFileAnhGoc + "TC.jpg", picAnhDoiTuong);
                if (picAnhDoiTuong.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            else
            {
                isHienAnhTC = false;
                MainForm.configs.LoadAnh(currentFileAnhGoc + ".VeHinh.jpg", picAnhDoiTuong);
                if (picAnhDoiTuong.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
        }
    }
}
