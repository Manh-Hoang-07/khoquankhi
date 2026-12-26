using Microsoft.Win32;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SilverSea.Video.Tools.CHCNetSDK;
using STM_KhaiThac_AnNinh.Core.Maps;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;


namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    public partial class ThongTinAnNinh : Form
    {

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
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền
        }

        

        private void ThongTinAnNinh_Load(object sender, EventArgs e)
        {
            try
            {
                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                lblThongTin.Text = objectAN.TenCam;
                lblNgayGio.Text = objectAN.EventDateTime.ToString("dd/MM/yyyy  HH:mm:ss");
                lblGps.Text = MapView.FormatText(objectAN.ViDo, objectAN.KinhDo);
                mapCard.ShowLocation(objectAN.ViDo, objectAN.KinhDo);

                if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO ĐÁM ĐÔNG" : "CROWD WARNING INFORMATION";
                    lblTieuDe.ForeColor = Color.Purple;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "ĐÁM ĐÔNG" : "CROWD";
                }
                else if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO VÙNG CẤM" : "WARNING INFORMATION FOR PROHIBITED AREA";
                    lblTieuDe.ForeColor = Color.DarkViolet;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "VÙNG CẤM" : "PROHIBITED ZONE";
                    picKM.Visible = true;
                }
                else if (objectAN.LoaiBaoCao == "vung_cam_km")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO VÙNG CẤM" : "WARNING INFORMATION FOR PROHIBITED AREA";
                    lblTieuDe.ForeColor = Color.DarkViolet;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "VÙNG CẤM" : "PROHIBITED ZONE";
                    picKM.Visible = true;
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO KHÓI CHÁY" : "FIRE SMOKE WARNING INFORMATION";
                    lblTieuDe.ForeColor = Color.DarkRed;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "KHÓI CHÁY" : "FIRE SMOKE";
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO ĐỐI TƯỢNG ĐEO KHẨU TRANG VÀ KÍNH RÂM" : "WARNING INFORMATION SUBJECT WEARING MASK AND SUNGLASSES";
                    lblTieuDe.ForeColor = Color.Purple;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "KHẨU TRANG VÀ KÍNH RÂM" : "MASKS AND SUNGLASSES";
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "THÔNG TIN CẢNH BÁO NGƯỜI NẰM XUỐNG NỀN" : "WARNING INFORMATION FOR PEOPLE TO GET TO THE GROUND";
                    lblTieuDe.ForeColor = Color.Purple;
                    lblBienSo.Text = StaticPool.language != "en-US" ? "NGƯỜI NẰM XUỐNG NỀN" : "PERSON LIES ON THE GROUND";
                }

                ImageService.LoadAnh(objectAN.PathImageAIObj, picObject);
                ImageService.LoadAnh(objectAN.PathImageToanCanhVeHinh, picAnhToanCanh);
                ImageService.LoadAnh(objectAN.PathImageToanCanhVeHinh + "KM.jpg", picKM);

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinAnNinh_Load", ex);
            }
        }

        private Bitmap VeHinhChuNhatLenAnh(string pathFile)
        {
            Bitmap image = ImageHelper.LoadNoLock(pathFile);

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
                if (picAnhToanCanh.Image != null && objectAN.PathImageToanCanhVeHinh != "")
                {
                    saveFileDialog1.FileName = objectAN.PathImageToanCanhVeHinh.Substring(objectAN.PathImageToanCanhVeHinh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = new Bitmap(picAnhToanCanh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            ImageService.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnCopyAnh_Click", ex);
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


        private void picBienSo_Click(object sender, EventArgs e)
        {
            try
            {
                if (System.IO.File.Exists(objectAN.PathImageToanCanh))
                {
                    /// Hiển thị và copy ảnh gốc
                    Image img = Bitmap.FromFile(objectAN.PathImageToanCanh);
                    frmViewImage frm = new frmViewImage();
                    frm.CurrentImage = img;
                    frm.ShowDialog();
                }

            }
            catch (Exception ex)
            {
            }
        }

        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            await VideoPlayback.XemVideoSuKien(Convert.ToInt32(objectAN.MaSoDiemGS), objectAN.TenCam, Convert.ToDateTime(objectAN.EventDateTime), objectAN.IndexCam);
        }
    }

}
