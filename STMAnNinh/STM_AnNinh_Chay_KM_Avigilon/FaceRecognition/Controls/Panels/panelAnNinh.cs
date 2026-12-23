using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Controls.Panels
{
    public partial class panelAnNinh : UserControl
    {
        private KetQuaObjectAI objectAN = null;
        public KetQuaObjectAI ObjectAN
        {
            get { return objectAN; }
            set
            {
                objectAN = value;
                if (napSanAnh != null)
                {
                    ImageService.ThayAnh(pictureBoxFaceImage, napSanAnh);
                }
                else if (!string.IsNullOrEmpty(objectAN.PathImageAIObj))
                {
                    ImageService.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n") + CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n") + CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "vu_khi")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Crimson);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VŨ KHÍ\n" : "WEAPON\n") + CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHÓI CHÁY\n" : "FIRE SMOKE\n") + CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n") +  objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n") + CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "RỜI VỊ TRÍ\n" : "LEAVE POSITION\n") + CameraAndTime());
                }
            }
        }
        // Camera và giờ mỗi thứ một dòng; tên camera dài thì rút gọn bằng "…" để không đẩy mất dòng giờ
        private string CameraAndTime()
        {
            string camera = objectAN.TenCam ?? "";
            int width = labelThongTin.ClientSize.Width - 4;
            if (TextRenderer.MeasureText(camera, labelThongTin.Font).Width > width)
            {
                while (camera.Length > 1 && TextRenderer.MeasureText(camera + "…", labelThongTin.Font).Width > width)
                    camera = camera.Substring(0, camera.Length - 1);
                camera += "…";
            }
            return camera + "\n" + objectAN.EventDateTime.ToString("HH:mm:ss");
        }

        public string MaUID = Ulid.NewUlid().ToString();

        Bitmap napSanAnh;

        /// <summary>Gán dữ liệu với ảnh đã đọc sẵn trên luồng nền (ImageService.DocAnhThuNho). Chỉ gọi trên luồng giao diện.</summary>
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anh)
        {
            napSanAnh = anh;
            try { ObjectAN = ketQua; }
            finally { napSanAnh = null; }
        }
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelAnNinh()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => pictureBoxFaceImage.Image != null);
        }
        private void panelAnNinh_Load(object sender, EventArgs e)
        {
        }

        // Sự kiện khói cháy về liên tục, mỗi thẻ mới chèn lên đầu và đẩy thẻ cũ sang phải: hai lần nhấp của một cú
        // nhấp đúp hay rơi vào hai thẻ khác nhau, DoubleClick của WinForms không nổ. Vì vậy tự nhận nhấp đúp theo
        // thời gian + vị trí chuột trên màn hình, và mở sự kiện của thẻ bị nhấp lần đầu (thẻ người dùng nhìn thấy).
        private class FirstClick
        {
            public KetQuaObjectAI Event;
            public string Uid;
            public Int64 RepeatCount;
            public Point Position;
            public int Tick;
        }
        private static FirstClick firstClick;

        private void card_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            Point position = Control.MousePosition;
            int now = Environment.TickCount;
            FirstClick first = firstClick;
            firstClick = null;

            Size tolerance = SystemInformation.DoubleClickSize;
            if (first != null
                && unchecked(now - first.Tick) <= SystemInformation.DoubleClickTime
                && Math.Abs(position.X - first.Position.X) <= tolerance.Width
                && Math.Abs(position.Y - first.Position.Y) <= tolerance.Height)
            {
                // mở sau khi xử lý xong chuột, trên form: thẻ này có thể bị gỡ bất cứ lúc nào
                Form owner = FindForm();
                if (owner != null)
                    owner.BeginInvoke((MethodInvoker)(() => ShowDetails(first, owner as MainForm)));
                return;
            }

            if (pictureBoxFaceImage.Image != null)
                firstClick = new FirstClick { Event = objectAN, Uid = MaUID, RepeatCount = countLapLai, Position = position, Tick = now };
        }

        private static void ShowDetails(FirstClick click, MainForm main)
        {
            // popup cảnh báo mới chờ đến khi đóng màn này (thẻ mới vẫn vào danh sách)
            main?.HoldAlertPopups();
            try { OpenDetail(click); }
            finally { main?.ReleaseAlertPopups(); }
        }

        private static void OpenDetail(FirstClick click)
        {
            // giống màn mở từ báo cáo; sự kiện không lưu bản ghi thì dùng màn gọn
            using (var detail = ThongTinChiTietCanhBao.ForLiveEvent(click.Event))
            {
                if (detail != null) { detail.ShowDialog(); return; }
            }
            AppState.configs.isKichHienThongTinBS = true;
            using (ThongTinAnNinh frm = new ThongTinAnNinh())
            {
                frm.MaUID = click.Uid;
                frm.countLapLai = click.RepeatCount;
                frm.ObjectAN = click.Event;
                frm.ShowDialog();
            }
        }
    }
}
