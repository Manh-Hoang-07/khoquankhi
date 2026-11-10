using Nest;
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
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class ThongTinBienSo2 : Form
    {
        public ThongTinBienSo2()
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
                        DateTime dtTime = item.Source.EventDateTime;
                        string bienSo = item.Source.PlateNumber;
                        lblBienSo.Text = bienSo;
                        bool isDoiChieuThanhCong = item.Source.IsDoiChieuThanhCong;
                        if(isDoiChieuThanhCong)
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


                        if (!MainForm.configs.localReport)
                        {
                            pathImageBienSo = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            pathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            pathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            pathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }

                        MainForm.configs.LoadAnh(pathImageBienSo, picMatDoiTuong0);
                        MainForm.configs.LoadAnh(pathImageToanCanhVeHinh, picAnhDoiTuong);

                        //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
                        string maubien = "Biển trắng";
                        if (item.Source.MauBien == 0)
                        {
                            maubien = "Biển trắng";
                            lblMauBien.BackColor = Color.White;
                        }
                        else if (item.Source.MauBien == 1)
                        {
                            maubien = "Biển xanh";
                            lblMauBien.BackColor = Color.Blue;
                        }
                        else if (item.Source.MauBien == 2)
                        {
                            maubien = "Biển đỏ";
                            lblMauBien.BackColor = Color.Red;
                        }
                        else if (item.Source.MauBien == 3)
                        {
                            maubien = "Biển vàng";
                            lblMauBien.BackColor = Color.Yellow;
                        }
                        lblMauBien.Text = "Màu biển: " + maubien;

                        string loaixe = "Xe mô tô";
                        //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
                        if (item.Source.VehicleType == -1)
                            loaixe = "Xe máy điện";
                        else if (item.Source.VehicleType == 0)
                            loaixe = "Xe gắn máy";
                        else if (item.Source.VehicleType == 1)
                            loaixe = "Xe mô tô";
                        else if (item.Source.VehicleType == 2)
                            loaixe = "Ôtô con";
                        else if (item.Source.VehicleType == 3)
                            loaixe = "Ôtô tải";
                        else if (item.Source.VehicleType == 4)
                            loaixe = "Ôtô khách";
                        lblLoaiXe.Text = "Loại xe: " + loaixe;

                        if (loaixe.Contains("Ôtô"))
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
                            else if (item.Source.MauXe == "gray")//xam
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

                        break;
                    }                    
                }
                btnXacNhanXuLy.Visible = isCanhBao;

                if (picAnhDoiTuong.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            panelXemAnh.Visible = true;
            chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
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
                        if(isCanhBao)
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSoCanhBao";
                        else
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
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
