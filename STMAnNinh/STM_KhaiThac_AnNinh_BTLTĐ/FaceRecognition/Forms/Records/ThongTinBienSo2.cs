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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Results;

namespace STM_KhaiThac_AnNinh.Forms.Records
{
    public partial class ThongTinBienSo2 : Form
    {
        public ThongTinBienSo2()
        {
            InitializeComponent();
            Lang.Apply(this);
      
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

                ISearchResponse<BienSoLuuES> response = AppState.configs.clientES.Search<BienSoLuuES>(s => s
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



                        string pathImageBienSo = item.Source.PathImageBienSo;
                        string pathImagePhuongTien = item.Source.PathImagePhuongTien;
                        string pathImageToanCanh = item.Source.PathImageToanCanh;
                        string pathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;


                        if (!AppState.configs.localReport)
                        {
                            pathImageBienSo = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            pathImagePhuongTien = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            pathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            pathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }

                        AppState.configs.LoadAnh(pathImageBienSo, picMatDoiTuong0);
                        AppState.configs.LoadAnh(pathImageToanCanhVeHinh, picAnhDoiTuong);

                        //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
                        string maubien = Lang.T("Biển trắng");
                        if (item.Source.MauBien == 0)
                        {
                            maubien = Lang.T("Biển trắng");
                            lblMauBien.BackColor = Color.White;
                        }
                        else if (item.Source.MauBien == 1)
                        {
                            maubien = Lang.T("Biển xanh");
                            lblMauBien.BackColor = Color.Blue;
                        }
                        else if (item.Source.MauBien == 2)
                        {
                            maubien = Lang.T("Biển đỏ");
                            lblMauBien.BackColor = Color.Red;
                        }
                        else if (item.Source.MauBien == 3)
                        {
                            maubien = Lang.T("Biển vàng");
                            lblMauBien.BackColor = Color.Yellow;
                        }
                        lblMauBien.Text = Lang.T("Màu biển: ") + maubien;

                        string loaixe = Lang.T("Xe mô tô");
                        //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
                        if (item.Source.VehicleType == -1)
                            loaixe = Lang.T("Xe máy điện");
                        else if (item.Source.VehicleType == 0)
                            loaixe = Lang.T("Xe gắn máy");
                        else if (item.Source.VehicleType == 1)
                            loaixe = Lang.T("Xe mô tô");
                        else if (item.Source.VehicleType == 2)
                            loaixe = Lang.T("Ôtô con");
                        else if (item.Source.VehicleType == 3)
                            loaixe = Lang.T("Ôtô tải");
                        else if (item.Source.VehicleType == 4)
                            loaixe = Lang.T("Ôtô khách");
                        lblLoaiXe.Text = Lang.T("Loại xe: ") + loaixe;

                        if (loaixe.Contains(Lang.T("Ôtô")))
                        {
                            lblMauXe.ForeColor = Color.Black;
                            string mauxe = "";
                            if (item.Source.MauXe == "black")//Đen
                            {
                                mauxe = Lang.T("Đen");
                                lblMauXe.BackColor = Color.Black;
                                lblMauXe.ForeColor = Color.White;
                            }
                            else if (item.Source.MauXe == "white")//trang
                            {
                                mauxe = Lang.T("trắng");
                                lblMauXe.BackColor = Color.White;
                            }
                            else if (item.Source.MauXe == "gray")//xam
                            {
                                mauxe = Lang.T("xám");
                                lblMauXe.BackColor = Color.Gray;
                            }
                            else if (item.Source.MauXe.Contains("blue"))//Xanh nước biển
                            {
                                mauxe = Lang.T("xanh nước biển");
                                lblMauXe.BackColor = Color.Blue;
                            }
                            else if (item.Source.MauXe.Contains("red"))//do
                            {
                                mauxe = Lang.T("đỏ");
                                lblMauXe.BackColor = Color.Red;
                            }
                            else if (item.Source.MauXe.Contains("green"))//Xanh lá cây
                            {
                                mauxe = Lang.T("xanh lá cây");
                                lblMauXe.BackColor = Color.Green;
                            }
                            else if (item.Source.MauXe.Contains("cyan"))//Xanh lam
                            {
                                mauxe = "xanh lam";
                                lblMauXe.BackColor = Color.Cyan;
                            }
                            else if (item.Source.MauXe.Contains("brown"))//Nau
                            {
                                mauxe = Lang.T("nâu");
                                lblMauXe.BackColor = Color.Brown;
                            }
                            else if (item.Source.MauXe.Contains("beige"))//Be
                            {
                                mauxe = "be";
                                lblMauXe.BackColor = Color.Beige;
                            }
                            else if (item.Source.MauXe.Contains("bordeaux"))//Đỏ booc-đô
                            {
                                mauxe = Lang.T("đỏ bordeaux");
                                lblMauXe.BackColor = Color.Maroon;
                            }
                            else if (item.Source.MauXe.Contains("yellow"))//vang
                            {
                                mauxe = Lang.T("vàng");
                                lblMauXe.BackColor = Color.Yellow;

                            }
                            else if (item.Source.MauXe.Contains("orange"))//cam
                            {
                                mauxe = "cam";
                                lblMauXe.BackColor = Color.Orange;

                            }
                            else if (item.Source.MauXe.Contains("purple") || item.Source.MauXe.Contains("violet"))//tim
                            {
                                mauxe = Lang.T("tím");
                                lblMauXe.BackColor = Color.Purple;

                            }
                            else if (item.Source.MauXe.Contains("pink"))//hong
                            {
                                mauxe = Lang.T("hồng");
                                lblMauXe.BackColor = Color.Pink;
                            }

                            lblMauXe.Visible = true;
                            lblMauXe.Text = Lang.T("Màu xe: ") + mauxe;
                        }
                        else
                            lblMauXe.Visible = false;

                        isCanhBao = item.Source.IsDoiChieuThanhCong;

                        if (picAnhDoiTuong.Image != null)
                        {
                            System.Drawing.Image image = picAnhDoiTuong.Image;
                            using (Graphics g = Graphics.FromImage(image))
                            {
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

                                }
                            }
                        }

                        break;
                    }                    
                }
                btnXacNhanXuLy.Visible = isCanhBao;

                if (picAnhDoiTuong.Image != null)
                {
                    AppState.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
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
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    bmp.Save(copyAdrress, ImageFormat.Jpeg);
                }
             
            }
            catch (Exception ex)
            {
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
                if (AppState.configs.currentUser.Has("event_report.update"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {

                        string idEvent = idElasticBienSo;
                        string bangEvent = tenBang;
                        if (frm.LyDo == Lang.T("Bỏ qua"))
                        {
                            var response = AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_KiemDuyet>(idEvent, d => d
                            .Index(bangEvent)
                            .Doc(new BienSoLuuES_KiemDuyet
                            {
                                TocDoXe = 2,
                                LyDoBoBienSo = frm.LyDo,
                                ChucVu = AppState.configs.currentUser.Name
                            }));
                            if (response.Result == Result.Updated)
                            {

                            }
                        }
                        else
                        {
                            var response = AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_KiemDuyet>(idEvent, d => d
                            .Index(bangEvent)
                            .Doc(new BienSoLuuES_KiemDuyet
                            {
                                TocDoXe = 1,
                                LyDoBoBienSo = frm.LyDo,
                                ChucVu = AppState.configs.currentUser.Name
                            }));
                            if (response.Result == Result.Updated)
                            {

                            }    
                        }

                        AppState.configs.thongTinObjectKhongHienThi.idElasticBienSo = idElasticBienSo;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 2;
                        if(isCanhBao)
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSoCanhBao";
                        else
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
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
                AppState.configs.LoadAnh(currentFileAnhGoc + "TC.jpg", picAnhDoiTuong);
                if (picAnhDoiTuong.Image != null)
                {
                    AppState.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            else
            {
                isHienAnhTC = false;
                AppState.configs.LoadAnh(currentFileAnhGoc + ".VeHinh.jpg", picAnhDoiTuong);
                if (picAnhDoiTuong.Image != null)
                {
                    AppState.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
        }
    }
}
