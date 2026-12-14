
using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using SilverSea.Video.Tools;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Records.Details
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
                    picKM.Visible = true;
                }
                else if (objectAN.LoaiBaoCao == "vu_khi")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO VŨ KHÍ" : "WEAPON WARNING INFORMATION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Crimson;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "VŨ KHÍ" : "WEAPON";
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
                picBienSo.Image = STM_AnNinh.Core.Reports.ReportImages.Load(objectAN.PathImageAIObj);

                picKM.Image = STM_AnNinh.Core.Reports.ReportImages.Load(objectAN.PathImageToanCanh2);

                if (!string.IsNullOrEmpty(objectAN.PathImageToanCanhVeHinh))
                {
                    picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectAN.PathImageToanCanhVeHinh);
                }
                else
                {
                    picAnhToanCanh.Image = STM_AnNinh.Core.Reports.ReportImages.Load(objectAN.PathImageToanCanh);
                }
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
                    picKM.Visible = true;
                }
                else if (objectAN.LoaiBaoCao == "vu_khi")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO VŨ KHÍ" : "WEAPON WARNING INFORMATION";
                    lblTieuDe.BackColor = lblThongTin.BackColor = btnCopyAnh.BackColor = Color.Crimson;
                    lblTieuDe.ForeColor = lblThongTin.ForeColor = btnCopyAnh.ForeColor = Color.White;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "VŨ KHÍ" : "WEAPON";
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

                picBienSo.Image = STM_AnNinh.Core.Reports.ReportImages.Load(objectAN.PathImageAIObj);

                picKM.Image = STM_AnNinh.Core.Reports.ReportImages.Load(objectAN.PathImageToanCanh2);

                if (!string.IsNullOrEmpty(objectAN.PathImageToanCanhVeHinh))
                {
                    picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectAN.PathImageToanCanhVeHinh);
                }
                else
                {
                    picAnhToanCanh.Image = STM_AnNinh.Core.Reports.ReportImages.Load(objectAN.PathImageToanCanh);
                }
                if (picAnhToanCanh.Image != null)
                {
                    btnBatZoom.Visible = true;
                    ImageService.SaveImage((Bitmap)picAnhToanCanh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
                txtTenDiemGS.Text = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: " + objectAN.TenCam;
                txtKinhDo.Text = StaticPool.language != "en-US" ? "Kinh độ : " : "Longitude: " + objectAN.KinhDo;
                txtViDo.Text = StaticPool.language != "en-US" ? "Vĩ độ : " : "Latitude: " + objectAN.ViDo;

                AppState.configs.isKichHienThongTinBS = false;
            }
            catch (Exception ex)
            {
            }
        }
        private Bitmap VeHinhChuNhatLenAnh(string pathFile)
        {
            Bitmap image;
            using (var source = STM_AnNinh.Core.Reports.ReportImages.Load(pathFile))
            {
                if (source == null) return null;
                image = new Bitmap(source);
            }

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
                string anh = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(objectAN.PathImageToanCanh);
                if (anh != "")
                {
                    saveFileDialog1.FileName = objectAN.PathImageToanCanh.Substring(objectAN.PathImageToanCanh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(anh, copyAdrress);
                    }
                }
            }
            catch (Exception ex)
            {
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

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (panelXemAnh.Visible == false)
            {
                panelXemAnh.Visible = true;
                StaticPool.MoXemAnh(chromiumWebBrowser1, picAnhToanCanh.Image);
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
    }
}
