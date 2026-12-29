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
                else if (!daDocSanAnh && !string.IsNullOrEmpty(objectAN.PathImageAIObj))
                {
                    ImageService.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    ShowCaption(Color.DarkOrange, "VÙNG CẤM", "PROHIBITED ZONE", CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    ShowCaption(Color.Purple, "ĐÁM ĐÔNG", "CROWD", CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "vu_khi")
                {
                    ShowCaption(Color.Crimson, "VŨ KHÍ", "WEAPON", CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    ShowCaption(Color.DarkRed, "KHÓI CHÁY", "FIRE SMOKE", CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    ShowCaption(Color.Purple, "KHẨU TRANG & KÍNH RÂM", "MASKS & SUNGLASSES", objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    ShowCaption(Color.DarkOrange, "NGƯỜI NẰM", "FALL", CameraAndTime());
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    ShowCaption(Color.DarkRed, "RỜI VỊ TRÍ", "LEAVE POSITION", CameraAndTime());
                }
            }
        }
        // Loại cảnh báo chữ đậm, camera và giờ bên dưới; hai nhãn tự cao theo chữ, ảnh lấy phần còn lại
        private void ShowCaption(Color color, string titleVi, string titleEn, string info)
        {
            foreach (Label label in new[] { labelTitle, labelThongTin })
            {
                UiHelper.SetControlPropertyValue(label, "BackColor", color);
                UiHelper.SetControlPropertyValue(label, "ForeColor", Color.White);
            }
            UiHelper.SetControlPropertyValue(labelTitle, "Text", StaticPool.language != "en-US" ? titleVi : titleEn);
            UiHelper.SetControlPropertyValue(labelThongTin, "Text", info);
        }

        // nhãn tắt UseMnemonic nên lúc đo cũng phải tính "&" như một chữ thường, nếu không tên có "&" bị tràn dòng
        private int TextWidth(string text)
        {
            return TextRenderer.MeasureText(text, labelThongTin.Font, Size.Empty, TextFormatFlags.NoPrefix).Width;
        }

        // Camera và giờ mỗi thứ một dòng; tên camera dài thì rút gọn bằng "…" để không đẩy mất dòng giờ
        private string CameraAndTime()
        {
            string camera = objectAN.TenCam ?? "";
            // nhãn cần thêm lề quanh chữ so với số đo, chừa một chiều cao chữ cho chắc (đúng cả khi Windows phóng chữ)
            int width = labelThongTin.ClientSize.Width - labelThongTin.Font.Height;
            if (TextWidth(camera) > width)
            {
                while (camera.Length > 1 && TextWidth(camera + "…") > width)
                    camera = camera.Substring(0, camera.Length - 1);
                camera += "…";
            }
            return camera + "\n" + objectAN.EventDateTime.ToString("HH:mm:ss");
        }

        public string MaUID = Ulid.NewUlid().ToString();

        Bitmap napSanAnh;
        bool daDocSanAnh;   // true trong GanDuLieu: đã thử đọc ảnh trên luồng nền, null thì không đọc lại trên giao diện

        /// <summary>Gán dữ liệu với ảnh đã đọc sẵn trên luồng nền (ImageService.DocAnhThuNho). Chỉ gọi trên luồng giao diện.</summary>
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anh)
        {
            napSanAnh = anh;
            daDocSanAnh = true;
            try { ObjectAN = ketQua; }
            finally { napSanAnh = null; daDocSanAnh = false; }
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
