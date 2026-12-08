using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
using System.Security.AccessControl;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Records;

namespace STM_AnNinh.Controls
{
    public partial class panelBienSo : UserControl
    {
        private KetQuaObjectAI objectBS = null;
        public KetQuaObjectAI ObjectBS
        {
            get { return objectBS; }
            set
            {
                objectBS = value;
                HienChu();

                string fileAnh = FileAnhHienThi(objectBS);
                if (fileAnh != null)
                    AppState.configs.LoadAnh(fileAnh, pictureBoxBSImage);
            }
        }

        // Gán dữ liệu với ảnh đã nạp sẵn (NapAnhThuNho) để luồng giao diện không phải đọc và giải mã file
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anh)
        {
            objectBS = ketQua;
            HienChu();
            pictureBoxBSImage.Image = anh;
        }

        // Gọi được trên luồng nền. Ảnh được thu nhỏ về cỡ thẻ để mỗi lần vẽ lại danh sách không phải co giãn ảnh lớn
        public static Bitmap NapAnhThuNho(KetQuaObjectAI ketQua)
        {
            try
            {
                string fileAnh = FileAnhHienThi(ketQua);
                if (fileAnh == null)
                    return null;

                using (var luong = new FileStream(fileAnh, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (Image goc = Image.FromStream(luong))
                {
                    Bitmap nho = new Bitmap(Math.Min(goc.Width, 320), Math.Min(goc.Height, 240), PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(nho))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.DrawImage(goc, 0, 0, nho.Width, nho.Height);
                    }
                    return nho;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                return null;
            }
        }

        private static string FileAnhHienThi(KetQuaObjectAI ketQua)
        {
            if (File.Exists(ketQua.PathImagePhuongTien))
                return ketQua.PathImagePhuongTien;
            if (File.Exists(ketQua.PathImageAIObj))
                return ketQua.PathImageAIObj;
            if (File.Exists(ketQua.PathImageToanCanhVeHinh))
                return ketQua.PathImageToanCanhVeHinh;
            return null;
        }

        private void HienChu()
        {
            if (objectBS.IsDoiChieuOK || !objectBS.IsDungDinhDangBS)
            {
                AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
            }
            AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectBS.BienSo + " \n" + objectBS.TenCam + " " + objectBS.EventDateTime.ToString("HH:mm:ss"));
        }

        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelBienSo()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => pictureBoxBSImage.Image != null);
        }
        private void panelBienSo_Load(object sender, EventArgs e)
        {

        }


        public Bitmap FaceImage
        {
            set { AppState.configs.SetControlPropertyValue(pictureBoxBSImage, "Image", value); }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxBSImage.Image != null)
            {
                ThongTinBienSo frm = new ThongTinBienSo();
                frm.MaUID = this.MaUID;
                frm.countLapLai = this.countLapLai;
                frm.ObjectBS = this.objectBS;
                frm.ShowDialog();
            }
        }


    }
}
