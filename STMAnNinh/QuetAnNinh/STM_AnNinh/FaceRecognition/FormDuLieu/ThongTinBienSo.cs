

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
using GMap.NET.WindowsForms.Markers;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using System.Security.AccessControl;

namespace STM_AnNinh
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
            }
        }


        public ThongTinBienSo()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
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
                txtDonViTruyTim.Text = objectBS.TenDoiTuong;
                txtGhiChu.Text = objectBS.GhiChuBienSoDen;

                if (objectBS.IsDoiChieuOK)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO BIỂN SỐ TRONG DANH SÁCH" : "VEHICLE INFOMATION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = lblTime.BackColor = Color.FromArgb(255, 128, 0);
                    
                }
                else
                {
                    btnDangKyXe.Visible = true;
                }

                if (File.Exists(objectBS.PathImageAIObj))
                {
                    //picBienSo.Image = new Bitmap(Image.FromFile(objectBS.PathImageAIObj));
                    MainForm.configs.LoadAnh(objectBS.PathImageAIObj, picBienSo);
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
                    MainForm.configs.SaveImage((Bitmap)picAnhToanCanh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }

                txtTenDiemGS.Text = "Tên điểm GS: " + objectBS.TenCam;

                if (!string.IsNullOrEmpty(objectBS.KinhDo) && objectBS.KinhDo != "0")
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
                //MessageBox.Show(ex.ToString());
            }
        }
        private Bitmap VeHinhChuNhatLenAnh (string pathFile)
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
                //logger.Error(ex.ToString());
            }
        }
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

                double _vido = 0;
                double _kinhDo = 0;
                double.TryParse(objectBS.ViDo + "", out _vido);
                double.TryParse(objectBS.KinhDo + "", out _kinhDo);
                Console.WriteLine("hien thi thong tin toa do: " + _vido + " - " + _kinhDo);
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
                marker.ToolTipText = $"{bsText} {objectBS.BienSo}.\n - {locationText} {objectBS.TenCam}.\n - {viDoText}: {pointCam.Lat}.\n - {kinhDoText}: {pointCam.Lng}";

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
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = "Zoom";
                return;
            }
            else
            {
                panelXemAnh.Visible = false;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = "Zoom Off";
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
            string loaiXe = objectBS.LoaiXeByAI;
            string loaiXeText = StaticPool.language != "en-US" ? "Loại xe: " : "Vehicle Type: ";
            string tenloaixe = "Xe mô tô";
            //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
            if (loaiXe == "motor")
                tenloaixe = StaticPool.language != "en-US" ? "Xe mô tô" : "Motor";
            else if (loaiXe == "car")
                tenloaixe = StaticPool.language != "en-US" ? "Ôtô con" : "Car";
            else if (loaiXe == "truck")
                tenloaixe = StaticPool.language != "en-US" ? "Ôtô tải" : "Truck";
            else if (loaiXe == "bus")
                tenloaixe = StaticPool.language != "en-US" ? "Ôtô khách" : "Bus";
            lblLoaiXe.Text = loaiXeText + tenloaixe;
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
                else if (mauXe.Contains("grey"))//xam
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
            else if (tenloaixe.Contains("Car") || tenloaixe.Contains("Truck") || tenloaixe.Contains("Bus"))
            {
                lblMauXe.Visible = true;
                lblMauXe.Text = "Vehicle color: " + objectBS.MauXe;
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
            //try
            //{
            //    //if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
            //    {
            //        //frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
            //        //if (frm.ShowDialog() == DialogResult.OK)
            //        {



            //            Int64 idFaceEvent = IDEvent;
            //            string bangEvent = tblTenBang;


            //            MainForm.configs.thongTinObjectKhongHienThi.idEvent = IDEvent;
            //            MainForm.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
            //            MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 3;
            //            lblTieuDe.Text = "BIỂN SỐ";
            //            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
            //        }
            //        //}
            //        //else
            //        //{
            //        //    frmMessage frm = new frmMessage();
            //        //    frm.Message = "Tài khoản của bạn không được quyền thao tác này";
            //        //    frm.ShowDialog();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
            //this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnDangKyXe_Click(object sender, EventArgs e)
        {
            if (objectBS != null)
            {
                frmChiTietXeCB f = new frmChiTietXeCB();
                f.PlateNumber = objectBS.BienSo;
                if (f.ShowDialog() == DialogResult.OK)
                {
                    MainForm.configs.LoadVehicle();
                }
            }
           
        }
    }
}
