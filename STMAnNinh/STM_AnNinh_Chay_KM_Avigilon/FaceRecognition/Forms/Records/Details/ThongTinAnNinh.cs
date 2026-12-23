using System;
using System.Drawing;
using System.Windows.Forms;
using SilverSea.Video.Tools;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class ThongTinAnNinh : Form
    {
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        private KetQuaObjectAI objectAN = null;
        /// <summary>Gán lại được khi cửa sổ cảnh báo đang mở nhận sự kiện mới.</summary>
        public KetQuaObjectAI ObjectAN
        {
            get { return objectAN; }
            set
            {
                objectAN = value;
                ShowData();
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

        /// <summary>Popup còn đang tự đếm ngược, người dùng chưa thao tác gì: được thay bằng sự kiện mới hơn.</summary>
        internal bool CanReplace { get { return timerAutoClose.Enabled; } }

        public ThongTinAnNinh()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Security event information";
            btnCopyAnh.Text = "Save image";
            btnAlertVideo.Text = "Alert video";
            lblKey_lblBienSo.Text = "Alert type";
            lblKey_lblNgayGio.Text = "Time";
            lblKey_lblGps.Text = "GPS";
        }

        private void ThongTinAnNinh_Load(object sender, EventArgs e)
        {
            AppState.configs.isKichHienThongTinBS = false;
        }

        void ShowData()
        {
            try
            {
                lblThongTin.Text = string.IsNullOrWhiteSpace(objectAN.TenCam) ? "—" : objectAN.TenCam;
                lblNgayGio.Text = objectAN.EventDateTime.ToString("dd/MM/yyyy  HH:mm:ss");
                ShowType(objectAN.LoaiBaoCao);
                // chỉ các loại có tự ghi video (như báo cáo: đám đông, vũ khí, ngã, khói cháy)
                bool coGhiVideo = objectAN.LoaiBaoCao == "khoi_chay" || objectAN.LoaiBaoCao == "vu_khi"
                                  || objectAN.LoaiBaoCao == "dam_dong" || objectAN.LoaiBaoCao == "nga";
                btnAlertVideo.Visible = coGhiVideo && !string.IsNullOrEmpty(objectAN.FileAnh) && AccessManager.Can("video.view");
                string gps = EventItem.FormatGps(objectAN.ViDo, objectAN.KinhDo);
                lblGps.Text = gps == "" ? "—" : gps;
                mapCard.ShowLocation(objectAN.ViDo, objectAN.KinhDo);

                picObject.Image = ReportImages.Load(objectAN.PathImageAIObj);
                picKM.Image = ReportImages.Load(objectAN.PathImageToanCanh2);
                picAnhToanCanh.Image = !string.IsNullOrEmpty(objectAN.PathImageToanCanhVeHinh)
                    ? VeHinhChuNhatLenAnh(objectAN.PathImageToanCanhVeHinh)
                    : ReportImages.Load(objectAN.PathImageToanCanh);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi hiện thông tin cảnh báo an ninh", ex);
            }
        }

        void ShowType(string type)
        {
            string title, name;
            Color color = Color.Purple;
            switch (type)
            {
                case "dam_dong":
                    title = ReportText.T("Cảnh báo đám đông", "Crowd warning");
                    name = ReportText.T("Đám đông", "Crowd");
                    break;
                case "vung_cam":
                    title = ReportText.T("Cảnh báo vùng cấm", "Prohibited area warning");
                    name = ReportText.T("Vùng cấm", "Prohibited zone");
                    color = Color.DarkViolet;
                    break;
                case "vu_khi":
                    title = ReportText.T("Cảnh báo vũ khí", "Weapon warning");
                    name = ReportText.T("Vũ khí", "Weapon");
                    color = Color.Crimson;
                    break;
                case "khoi_chay":
                    title = ReportText.T("Cảnh báo khói cháy", "Fire smoke warning");
                    name = ReportText.T("Khói cháy", "Fire smoke");
                    color = Color.DarkRed;
                    break;
                case "khautrang_kinhram":
                    title = ReportText.T("Cảnh báo đối tượng đeo khẩu trang và kính râm", "Mask and sunglasses warning");
                    name = ReportText.T("Khẩu trang và kính râm", "Mask and sunglasses");
                    break;
                case "nga":
                    title = ReportText.T("Cảnh báo người nằm xuống nền", "Person on the ground warning");
                    name = ReportText.T("Người nằm xuống nền", "Person on the ground");
                    break;
                case "roi_di":
                    title = ReportText.T("Cảnh báo người rời vị trí", "Person left position warning");
                    name = ReportText.T("Người rời vị trí", "Left position");
                    break;
                default:
                    title = ReportText.T("Cảnh báo", "Alert");
                    name = "—";
                    break;
            }
            lblTieuDe.Text = title;
            lblTieuDe.ForeColor = color;
            lblBienSo.Text = name;
            picKM.Visible = type == "vung_cam";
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

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            // đang chọn nơi lưu thì không để popup tự đóng
            timerAutoClose.Stop();
            lblTime.Visible = false;
            try
            {
                string anh = ReportImages.ToLocalFile(objectAN.PathImageToanCanh);
                if (anh == "") return;
                saveFileDialog1.FileName = objectAN.PathImageToanCanh.Substring(objectAN.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    System.IO.File.Copy(anh, saveFileDialog1.FileName, true);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được ảnh cảnh báo", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        private async void btnAlertVideo_Click(object sender, EventArgs e)
        {
            // xem video thì không để popup tự đóng giữa chừng
            timerAutoClose.Stop();
            lblTime.Visible = false;
            btnAlertVideo.Enabled = false;
            try { await STM_AnNinh.Core.Video.AlertVideoPlayer.PlayAsync(this, objectAN.FileAnh); }
            finally { btnAlertVideo.Enabled = true; }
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

    }
}
