
using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using SilverSea.Video.Tools;
//using GMap.NET;
//using GMap.NET.MapProviders;
//using GMap.NET.WindowsForms;
//using GMap.NET.WindowsForms.Markers;
using OfficeOpenXml;
using System.Runtime.InteropServices;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;

namespace STM_AnNinh
{
    public partial class ThongTinAnNinh : Form
    {

        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        private KetQuaObjectAI objectAN = null;
        public KetQuaObjectAI ObjectAN
        {
            get { return objectAN; }
            set
            {
                objectAN = value;
            }
        }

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


        public ThongTinAnNinh()
        {
            InitializeComponent();


        }

        private void ThongTinAnNinh_Load(object sender, EventArgs e)
        {
            try
            {
                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                lblThongTin.Text = objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"); ;

                if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO ĐÁM ĐÔNG" : "CROWD WARNING INFORMATION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Purple;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "ĐÁM ĐÔNG" : "CROWD";
                }
                else if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO VÙNG CẤM" : "WARNING INFORMATION FOR PROHIBITED AREA";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.DarkViolet;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "VÙNG CẤM" : "PROHIBITED ZONE";
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO KHÓI CHÁY" : "FIRE SMOKE WARNING INFORMATION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.DarkRed;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "KHÓI CHÁY" : "FIRE SMOKE";
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO ĐỐI TƯỢNG ĐEO KHẨU TRANG VÀ KÍNH RÂM" : "WARNING INFORMATION SUBJECT WEARING MASK AND SUNGLASSES";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Purple;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "KHẨU TRANG VÀ KÍNH RÂM" : "MASKS AND SUNGLASSES";
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO NGƯỜI NẰM XUỐNG NỀN" : "WARNING INFORMATION FOR PEOPLE TO GET TO THE GROUND";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Purple;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "NGƯỜI NẰM XUỐNG NỀN" : "PERSON LIES ON THE GROUND";
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO NGƯỜI RỜI VỊ TRÍ" : "WARNING INFORMATION FOR PEOPLE LEAVE POSITION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Purple;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "NGƯỜI RỜI VỊ TRÍ" : "LEAVE POSITION";
                }
                else if (objectAN.LoaiBaoCao == "danh_nhau")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO ĐÁNH NHAU" : "FIGHT DETECTION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Purple;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "ĐÁNH NHAU" : "Fight Detection";
                }

                if (File.Exists(objectAN.PathImageAIObj))
                {
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, picBienSo);
                    //picBienSo.Image = new Bitmap(Image.FromFile(objectAN.PathImageAIObj));
                }
                else
                {
                    picBienSo.Image = null;
                }

                if (File.Exists(objectAN.PathImageToanCanhVeHinh))
                {
                    MainForm.configs.LoadAnh(objectAN.PathImageToanCanhVeHinh, picAnhToanCanh);
                    //picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectAN.PathImageToanCanhVeHinh);
                }
                else
                {
                    if (File.Exists(objectAN.PathImageToanCanh))
                    {
                        //picAnhToanCanh.Image = Image.FromFile(objectAN.PathImageToanCanh);
                        MainForm.configs.LoadAnh(objectAN.PathImageToanCanh, picAnhToanCanh);
                    }
                    else
                    {
                        picAnhToanCanh.Image = null;
                    }
                }
                if (picAnhToanCanh.Image != null)
                {
                    btnBatZoom.Visible = true;
                    MainForm.configs.SaveImage((Bitmap)picAnhToanCanh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
                txtTenDiemGS.Text = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: " + objectAN.TenCam;
                txtKinhDo.Text = StaticPool.language != "en-US" ? "Kinh độ : " : "Longitude: " + objectAN.KinhDo;
                txtViDo.Text = StaticPool.language != "en-US" ? "Vĩ độ : " : "Latitude: " + objectAN.ViDo;

                if (!string.IsNullOrEmpty(objectAN.KinhDo) && objectAN.KinhDo != "0")
                {
                    khoiTaoMapControl();

                    hienViTriCamera();
                }
                else
                {
                    // Ẩn Panel2
                    splitContainer1.Panel2Collapsed = true;
                }

                MainForm.configs.isKichHienThongTinBS = false;
            }
            catch (Exception ex)
            {
                MainForm.configs.LogError(ex);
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
                g.DrawRectangle(penRed, objectAN.RecPhuongTien);
            }
            return image;
        }

        private void picAnhToanCanh_DoubleClick(object sender, EventArgs e)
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
                if (System.IO.File.Exists(objectAN.PathImageToanCanh))
                {
                    saveFileDialog1.FileName = objectAN.PathImageToanCanh.Substring(objectAN.PathImageToanCanh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(objectAN.PathImageToanCanh, copyAdrress);
                    }
                }

            }
            catch (Exception ex)
            {
                MainForm.configs.LogError(ex);
                //logger.Error(ex.ToString());
            }
        }

        #region Map
        GMapOverlay markers = new GMapOverlay("markers");

        private void khoiTaoMapControl()
        {
            try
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
            catch (Exception ex)
            { 
                MainForm.configs.LogError(ex);
            }
            

        }

        private void hienViTriCamera()
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();

                double _vido = 0;
                double _kinhDo = 0;
                double.TryParse(objectAN.ViDo + "", out _vido);
                double.TryParse(objectAN.KinhDo + "", out _kinhDo);
                Console.WriteLine("hien thi thong tin toa do: " + _vido + " - " + _kinhDo);
                if (_vido != 0 && _kinhDo != 0)
                {
                    txtViDo.Visible = true;
                    txtKinhDo.Visible = true;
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
                string bsText = StaticPool.language != "en-US" ? "Cảnh báo an ninh" : "Security alert";
                if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    bsText = StaticPool.language != "en-US" ? "CẢNH BÁO ĐÁM ĐÔNG" : "CROWD WARNING";
                }
                else if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    bsText = StaticPool.language != "en-US" ? "VÙNG CẤM" : "PROHIBITED ZONE";
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    bsText = StaticPool.language != "en-US" ? "KHÓI CHÁY" : "FIRE SMOKE";
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    bsText = StaticPool.language != "en-US" ? "KHẨU TRANG VÀ KÍNH RÂM" : "MASKS AND SUNGLASSES";
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    bsText = StaticPool.language != "en-US" ? "NGƯỜI NẰM XUỐNG NỀN" : "PERSON LIES ON THE GROUND";
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    bsText = StaticPool.language != "en-US" ? "NGƯỜI RỜI VỊ TRÍ" : "LEAVE POSITION";
                }
                else if (objectAN.LoaiBaoCao == "danh_nhau")
                {
                    bsText = StaticPool.language != "en-US" ? "ĐÁNH NHAU" : "FIGHT DETECTION";
                }
                string locationText = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: ";
                string viDoText = StaticPool.language != "en-US" ? "Vĩ độ" : "Lat";
                string kinhDoText = StaticPool.language != "en-US" ? "Kinh độ" : "Long";
                marker.ToolTipText = $"{bsText}\n - {locationText} {objectAN.TenCam}.\n - {viDoText}: {pointCam.Lat}.\n - {kinhDoText}: {pointCam.Lng}";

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

        private void hienViTriCamera2()
        {
            //try
            //{
            //    map.Overlays.Clear();
            //    markers.Clear();

            //    double _vido = Convert.ToDouble(objectAN.ViDo);
            //    double _kinhDo = Convert.ToDouble(objectAN.KinhDo);

            //    PointLatLng pointCam = new PointLatLng(_vido, _kinhDo);
            //    Bitmap iconCam = Properties.Resources.blue;

            //    GMarkerGoogle marker = new GMarkerGoogle(pointCam, iconCam);
            //    marker.ToolTip = new GMapToolTip(marker);
            //    marker.ToolTip.Fill = new SolidBrush(Color.DarkOrange);
            //    marker.ToolTip.Foreground = new SolidBrush(Color.White);
            //    marker.ToolTip.Stroke = new Pen(new SolidBrush(Color.Red));
            //    marker.ToolTip.Offset = new Point(30, -30);

            //    marker.ToolTipMode = MarkerTooltipMode.Always;

            //    if (objectAN.LoaiBaoCao == "dam_dong")
            //    {
            //        marker.ToolTipText = $" - CẢNH BÁO ĐÁM ĐÔNG \n - Tên điểm GS: {objectAN.TenCam}.\n - Vĩ độ: {pointCam.Lat}.\n - Kinh độ: {pointCam.Lng}";
            //    }
            //    else if (objectAN.LoaiBaoCao == "vung_cam")
            //    {
            //        marker.ToolTipText = $" - CẢNH BÁO VÙNG CẤM \n - Tên điểm GS: {objectAN.TenCam}.\n - Vĩ độ: {pointCam.Lat}.\n - Kinh độ: {pointCam.Lng}";
            //    }
            //    else
            //    {
            //        marker.ToolTipText = $" - CẢNH BÁO AN NINH \n - Tên điểm GS: {objectAN.TenCam}.\n - Vĩ độ: {pointCam.Lat}.\n - Kinh độ: {pointCam.Lng}";
            //    }

            //    markers.Markers.Add(marker);
            //    map.Overlays.Add(markers);

            //    map.Position = pointCam;

            //    map.Zoom--;
            //    map.Zoom++;

            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        #endregion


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

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (panelXemAnh.Visible == false)
            {
                panelXemAnh.Visible = true;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Tắt Zoom" : "Off Zoom";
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
        public bool IsRemove { get; set; } = false;
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            IsRemove = true;
            this.DialogResult = DialogResult.OK;
        }
    }
}
